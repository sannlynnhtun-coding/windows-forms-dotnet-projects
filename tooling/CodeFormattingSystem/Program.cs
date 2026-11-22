using System.Text;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

internal static class Program
{
    private static int Main(string[] args)
    {
        #region Check repository formatting

        var root = Path.GetFullPath(args.FirstOrDefault(a => !a.StartsWith("--")) ?? ".");
        var write = args.Contains("--write");
        var files = Directory
            .EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
            .Where(
                path => !Path
                .GetRelativePath(root, path)
                .Split(Path.DirectorySeparatorChar)
                .Any(part => part is "obj" or "bin" or ".vs" or "sourcecodester-downloads" or "artifacts"))
            .Order()
            .ToArray();
        var changed = 0;

        foreach (var file in files)
        {
            var source = File.ReadAllText(file);
            var formatted = new Layout(source).Apply();
            formatted = Regions.Apply(formatted);

            var before = CSharpSyntaxTree
                .ParseText(source)
                .GetRoot()
                .DescendantTokens()
                .Select(token => (token.RawKind, token.Text));
            var tree = CSharpSyntaxTree.ParseText(formatted);
            var after = tree.GetRoot().DescendantTokens().Select(token => (token.RawKind, token.Text));

            if (tree.GetDiagnostics().Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
                || !before.SequenceEqual(after))
                throw new InvalidOperationException("Formatting changed executable tokens: " + file);

            if (formatted == source)
                continue;

            changed++;

            Console.WriteLine(Path.GetRelativePath(root, file));

            if (args.Contains("--explain"))
            {
                var position = Enumerable
                    .Range(0, Math.Min(source.Length, formatted.Length))
                    .FirstOrDefault(index => source[index] != formatted[index]);

                Console.WriteLine(
                    "Existing: " + source
                    .Substring(
                    Math.Max(0, position - 40),
                    Math.Min(
                    160,
                    source.Length - Math.Max(
                    0,
                    position - 40)))
                    .Replace(
                    "\r",
                    "")
                    .Replace(
                    "\n",
                    "\\n"));

                Console.WriteLine(
                    "Expected: " + formatted
                    .Substring(
                    Math.Max(0, position - 40),
                    Math.Min(
                    160,
                    formatted.Length - Math.Max(
                    0,
                    position - 40)))
                    .Replace(
                    "\r",
                    "")
                    .Replace(
                    "\n",
                    "\\n"));
            }

            if (write)
                File.WriteAllText(file, formatted, new UTF8Encoding(false));
        }

        Console.WriteLine(
            $"{files.Length} files checked; {changed} {(write ? "formatted" : "require formatting")}. Executable tokens preserved.");

        return write || changed == 0 ? 0 : 1;

        #endregion
    }
}

internal sealed class Layout(string source)
{
    private readonly SyntaxNode root = CSharpSyntaxTree.ParseText(source).GetRoot();

    private readonly Dictionary<TextSpan, string> edits = new();

    private const int LineLength = 120;

    public string Apply()
    {
        #region Apply syntax aware line wrapping

        foreach (var node in root.DescendantNodes())
        {
            switch (node)
            {
                case ParameterListSyntax parameters when parameters.Parameters.Count > 0
                    && Long(parameters):
                    Wrap(
                        parameters.OpenParenToken,
                        parameters.Parameters.Select(p => p.GetFirstToken()),
                        Indent(parameters) + 4);
                    break;

                case ArgumentListSyntax arguments when arguments.Arguments.Count > 0 && Long(arguments):
                    Wrap(
                        arguments.OpenParenToken,
                        arguments.Arguments.Select(a => a.GetFirstToken()),
                        Indent(arguments) + 4);
                    break;

                case InitializerExpressionSyntax initializer when initializer.Expressions.Count > 0
                    && initializer.IsKind(SyntaxKind.ObjectInitializerExpression):
                    Initializer(
                        initializer.OpenBraceToken,
                        initializer.CloseBraceToken,
                        initializer.Expressions.Select(e => e.GetFirstToken()),
                        Indent(initializer));
                    break;

                case AnonymousObjectCreationExpressionSyntax anonymous when anonymous.Initializers.Count > 0:
                    Initializer(
                        anonymous.OpenBraceToken,
                        anonymous.CloseBraceToken,
                        anonymous.Initializers.Select(i => i.GetFirstToken()),
                        Indent(anonymous));
                    break;

                case AccessorListSyntax accessors:
                    foreach (var accessor in accessors.Accessors)
                        Before(accessor.GetFirstToken(), NewLine(Indent(accessors) + 4));

                    Before(accessors.CloseBraceToken, NewLine(Indent(accessors)));
                    break;

                case AttributeListSyntax attributes when attributes.Parent is MemberDeclarationSyntax:
                    After(attributes.CloseBracketToken, NewLine(Indent(attributes)));
                    break;

                case MemberAccessExpressionSyntax access when Long(access)
                    && IsChainRoot(access):
                    Chain(access, Indent(access) + 4);
                    break;

                case BinaryExpressionSyntax binary when binary.IsKind(SyntaxKind.LogicalAndExpression)
                    || binary.IsKind(SyntaxKind.LogicalOrExpression):
                    if (Long(binary))
                        Before(binary.OperatorToken, NewLine(Indent(binary) + 4));

                    break;

                case IfStatementSyntax guard when guard.Statement is ReturnStatementSyntax or ThrowStatementSyntax:
                    Before(guard.Statement.GetFirstToken(), NewLine(Indent(guard) + 4));
                    break;

                case CatchClauseSyntax clause when clause.Filter is not null && Long(clause.Filter):
                    Before(clause.Filter.WhenKeyword, NewLine(Indent(clause)));
                    break;

                case SwitchStatementSyntax statement:
                    foreach (var section in statement.Sections.Skip(1))
                        Before(section.GetFirstToken(), NewLine(Indent(statement) + 4, true));

                    break;
            }
        }

        #endregion

        #region Group declarations and related statements

        foreach (var node in root.DescendantNodesAndSelf())
        {
            var members = node switch
            {
                CompilationUnitSyntax unit => unit.Members,
                BaseNamespaceDeclarationSyntax space => space.Members,
                TypeDeclarationSyntax type => type.Members,
                _ => default
            };

            foreach (var member in members.Skip(1))
                Before(member.GetFirstToken(), NewLine(Indent(member), true));

            if (node is not BlockSyntax block)
                continue;

            for (var index = 1; index < block.Statements.Count; index++)
            {
                var previous = block.Statements[index - 1];
                var current = block.Statements[index];
                var related = previous is LocalDeclarationStatementSyntax && current is LocalDeclarationStatementSyntax
                    || AssignmentOwner(previous) is string owner && owner == AssignmentOwner(current)
                    || previous is LocalDeclarationStatementSyntax setup
                        && setup.Declaration.Variables.Any(
                            variable => variable.Identifier.ValueText == AssignmentOwner(
                            current))
                    || CollectionSetup(previous) is string collection && collection == CollectionSetup(current);

                Before(current.GetFirstToken(), NewLine(Indent(current), !related));
            }
        }

        return SourceText.From(source).WithChanges(edits.Select(edit => new TextChange(edit.Key, edit.Value))).ToString();

        #endregion
    }

    private bool Long(SyntaxNode node)
    {
        #region Measure declaration and expression width

        var line = source.LastIndexOf('\n', Math.Max(0, node.SpanStart - 1)) + 1;

        return node.ToString().Contains('\n') || node.Span.End - line > LineLength;

        #endregion
    }

    private int Indent(SyntaxNode node)
    {
        #region Read enclosing line indentation

        var start = source.LastIndexOf('\n', Math.Max(0, node.SpanStart - 1));
        var offset = start + 1;

        while (offset < source.Length && source[offset] is ' ' or '\t')
            offset++;

        return offset - start - 1;

        #endregion
    }

    private static string NewLine(int indent, bool blank = false) => (blank ? "\r\n\r\n" : "\r\n") + new string(
        ' ',
        indent);

    private void Wrap(SyntaxToken open, IEnumerable<SyntaxToken> items, int indent)
    {
        #region Place each list item on its own line

        foreach (var token in items)
            Before(token, NewLine(indent));

        #endregion
    }

    private void Initializer(SyntaxToken open, SyntaxToken close, IEnumerable<SyntaxToken> items, int indent)
    {
        #region Expand object initializer braces and members

        Before(open, NewLine(indent));

        Wrap(open, items, indent + 4);

        Before(close, NewLine(indent));

        #endregion
    }

    private void Chain(ExpressionSyntax expression, int indent)
    {
        #region Wrap chained member access without changing evaluation

        switch (expression)
        {
            case InvocationExpressionSyntax invocation:
                Chain(invocation.Expression, indent);
                break;

            case MemberAccessExpressionSyntax member:
                Chain(member.Expression, indent);
                Before(member.OperatorToken, NewLine(indent));
                break;
        }

        #endregion
    }

    private static bool IsChainRoot(MemberAccessExpressionSyntax access)
    {
        #region Distinguish fluent chains from qualified names

        SyntaxNode outer = access;

        if (outer.Parent is InvocationExpressionSyntax invocation && invocation.Expression == outer)
            outer = invocation;

        return outer.Parent is not MemberAccessExpressionSyntax
            && access.Expression.DescendantNodesAndSelf().OfType<InvocationExpressionSyntax>().Any();

        #endregion
    }

    private static string? AssignmentOwner(StatementSyntax statement)
    {
        #region Keep related property setup together

        if (statement is ExpressionStatementSyntax { Expression: AssignmentExpressionSyntax assignment })
        {
            return assignment.Left is MemberAccessExpressionSyntax member
                ? member.Expression.ToString()
                : assignment.Left.ToString();
        }

        return null;

        #endregion
    }

    private static string? CollectionSetup(StatementSyntax statement) =>
        statement is ExpressionStatementSyntax
        {
            Expression: InvocationExpressionSyntax
            {
                Expression: MemberAccessExpressionSyntax member
            }
        }
            && member.Name.Identifier.ValueText is "Add" or "AddRange" or "AddWithValue"
            ? member.Expression.ToString()
            : null;

    private void Before(SyntaxToken token, string whitespace) => Gap(
        token.GetPreviousToken().Span.End,
        token.SpanStart,
        whitespace);

    private void After(SyntaxToken token, string whitespace) => Gap(
        token.Span.End,
        token.GetNextToken().SpanStart,
        whitespace);

    private void Gap(int start, int end, string whitespace)
    {
        #region Preserve comments and directives while changing whitespace

        if (end < start)
            return;

        var span = TextSpan.FromBounds(start, end);
        var existing = source.Substring(start, end - start);

        if (existing.Trim().Length == 0
            && existing.Count(character => character == '\n') != whitespace.Count(
            character => character == '\n'))
            edits[span] = whitespace;

        #endregion
    }
}

internal static class Regions
{
    public static string Apply(string source)
    {
        #region Check region titles and declaration coverage

        var root = CSharpSyntaxTree.ParseText(source).GetRoot();
        var changes = new List<TextChange>();

        foreach (var space in ((CompilationUnitSyntax)root).Members.OfType<BaseNamespaceDeclarationSyntax>())
        {
            foreach (var trivia in space.GetLeadingTrivia())
            {
                if (trivia.GetStructure() is not RegionDirectiveTriviaSyntax region
                    || region.ToString().Trim() != "#region Related declarations")
                    continue;

                foreach (var directive in region.GetRelatedDirectives())
                    changes.Add(new TextChange(directive.FullSpan, ""));
            }
        }

        foreach (var block in root.DescendantNodes().OfType<BlockSyntax>())
        {
            var method = block.Parent;

            if (method is not (BaseMethodDeclarationSyntax or AccessorDeclarationSyntax or LocalFunctionStatementSyntax)
                || block.Statements.Count == 0)
                continue;

            var name = method switch
            {
                MethodDeclarationSyntax declaration => declaration.Identifier.ValueText,
                ConstructorDeclarationSyntax => "Initialize dependencies",
                AccessorDeclarationSyntax accessor => accessor.Keyword.ValueText + " value",
                LocalFunctionStatementSyntax local => local.Identifier.ValueText,
                _ => "Execute operation"
            };
            var title = Title(name, block);
            var regions = block
                .DescendantTrivia()
                .Select(trivia => trivia.GetStructure())
                .OfType<RegionDirectiveTriviaSyntax>()
                .ToArray();

            if (regions.Length == 1)
            {
                var region = regions[0];
                var old = region.ToString()["#region".Length..].Trim();

                if (old.Replace(" ", "").Equals(name.Replace(" ", ""), StringComparison.OrdinalIgnoreCase)
                    || old == title
                    || old is "Run application" or "Initialize form controls" or "Execute operation")
                {
                    var phases = block.Statements.Select(Phase).ToArray();
                    var split = name != "InitializeComponent" && phases.Length > 1
                        && region.Span.End < block.Statements[0].SpanStart
                        && block.DescendantTrivia().Count(trivia => trivia.IsDirective) == 2;

                    changes.Add(new TextChange(region.Span, "#region " + (split ? phases[0] : title)));

                    if (!split)
                        continue;

                    for (var index = 1; index < block.Statements.Count; index++)
                    {
                        if (phases[index] == phases[index - 1])
                            continue;

                        var statement = block.Statements[index];
                        var lineStart = source.LastIndexOf('\n', statement.SpanStart - 1) + 1;
                        var indent = source[lineStart..statement.SpanStart];

                        if (indent.Trim().Length == 0)
                            changes.Add(
                                new TextChange(
                                new TextSpan(lineStart, 0),
                                indent + "#endregion\r\n\r\n" + indent + "#region " + phases[index] + "\r\n\r\n"));
                    }
                }
            }
        }

        var members = root
            .DescendantNodes()
            .OfType<BaseNamespaceDeclarationSyntax>()
            .Select(space => space.Members)
            .Append(((CompilationUnitSyntax)root).Members);

        foreach (var declarations in members)
        {
            if (declarations.Count == 0
                || declarations.Any(
                    member => member is BaseNamespaceDeclarationSyntax
                    || member.DescendantNodes().OfType<BlockSyntax>().Any())
                || declarations.Any(
                    member => member.DescendantTrivia().Any(
                    trivia => trivia.GetStructure() is RegionDirectiveTriviaSyntax)))
                continue;

            var first = declarations[0];
            var last = declarations[^1];
            var indent = new string(' ', first.GetLocation().GetLineSpan().StartLinePosition.Character);
            var title = declarations.Any(member => member is RecordDeclarationSyntax) ? "Data contracts" : "Related declarations";

            changes.Add(new TextChange(new TextSpan(first.FullSpan.Start, 0), indent + "#region " + title + "\r\n\r\n"));
            changes.Add(new TextChange(new TextSpan(last.Span.End, 0), "\r\n\r\n" + indent + "#endregion"));
        }

        return Align(DescribeSteps(SourceText.From(source).WithChanges(changes).ToString()));

        #endregion
    }

    private static string DescribeSteps(string source)
    {
        #region Name regions after their concrete operation

        var root = CSharpSyntaxTree.ParseText(source).GetRoot();
        var changes = new List<TextChange>();

        foreach (var region in root
            .DescendantTrivia()
            .Select(trivia => trivia.GetStructure())
            .OfType<RegionDirectiveTriviaSyntax>())
        {
            var old = region.ToString()["#region".Length..].Trim();
            var block = region.ParentTrivia.Token.Parent?.AncestorsAndSelf().OfType<BlockSyntax>().FirstOrDefault();
            var statement = block?.Statements.FirstOrDefault(item => item.SpanStart > region.Span.End);
            string? title = null;

            if (old == "Prepare operation data" && statement is LocalDeclarationStatementSyntax local)
            {
                var names = local.Declaration.Variables.Select(variable => Words(variable.Identifier.ValueText));

                title = "Prepare " + string.Join(" and ", names);
            }
            else if (old == "Apply operation changes" && statement is ExpressionStatementSyntax expression)
            {
                if (expression.Expression is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax member })
                {
                    title = Words(member.Name.Identifier.ValueText);

                    if (member.Name.Identifier.ValueText is "Open" or "Close" or "Dispose" or "Commit" or "Rollback")
                        title += " " + Words(member.Expression.ToString());
                }
                else if (expression.Expression is AssignmentExpressionSyntax assignment)
                {
                    title = "Configure " + Words(
                        assignment.Left is MemberAccessExpressionSyntax property
                        ? property.Expression.ToString() : assignment.Left.ToString());
                }
            }

            if (title is not null && title.Length > 0)
                changes.Add(new TextChange(region.Span, "#region " + char.ToUpperInvariant(title[0]) + title[1..]));
        }

        return SourceText.From(source).WithChanges(changes).ToString();

        #endregion
    }

    private static string Words(string name) => Regex
        .Replace(name, "(?<=[a-z0-9])(?=[A-Z])", " ")
        .Replace('_', ' ')
        .ToLowerInvariant();

    private static string Phase(StatementSyntax statement) => statement switch
    {
        IfStatementSyntax { Statement: ReturnStatementSyntax or ThrowStatementSyntax } guard =>
            guard.Condition.ToString().Contains("IsSuccess") ? "Check operation result" : "Validate input",
        LocalDeclarationStatementSyntax => "Prepare operation data",
        ReturnStatementSyntax => "Return operation result",
        ThrowStatementSyntax => "Propagate operation failure",
        TryStatementSyntax => "Execute operation and handle failures",
        ForEachStatementSyntax or ForStatementSyntax or WhileStatementSyntax => "Process items",
        IfStatementSyntax or SwitchStatementSyntax => "Process conditional steps",
        _ => "Apply operation changes"
    };

    private static string Align(string source)
    {
        #region Align region directives and blank lines

        var tree = CSharpSyntaxTree.ParseText(source);
        var changes = new Dictionary<TextSpan, string>();
        var regions = tree
            .GetRoot()
            .DescendantTrivia()
            .Select(trivia => trivia.GetStructure())
            .OfType<DirectiveTriviaSyntax>()
            .Where(directive => directive is RegionDirectiveTriviaSyntax or EndRegionDirectiveTriviaSyntax);

        foreach (var directive in regions)
        {
            var start = source.LastIndexOf('\n', Math.Max(0, directive.SpanStart - 1)) + 1;
            var end = source.IndexOf('\n', directive.Span.End);
            end = end < 0 ? source.Length : end + 1;

            var next = end;

            while (next < source.Length && char.IsWhiteSpace(source[next]))
                next++;

            var nextLine = source.LastIndexOf('\n', Math.Max(0, next - 1)) + 1;
            var indent = source[nextLine..next];

            if (directive is EndRegionDirectiveTriviaSyntax)
            {
                var opening = directive.GetRelatedDirectives().OfType<RegionDirectiveTriviaSyntax>().FirstOrDefault();

                if (opening is not null)
                {
                    var openingLine = source.LastIndexOf('\n', Math.Max(0, opening.SpanStart - 1)) + 1;

                    indent = source[openingLine..opening.SpanStart];
                }

                var previous = start;

                while (previous > 0 && char.IsWhiteSpace(source[previous - 1]))
                    previous--;

                changes[TextSpan.FromBounds(previous, start)] = "\r\n\r\n";
            }
            else
            {
                changes[TextSpan.FromBounds(end, next)] = "\r\n" + indent;

                var previous = start;

                while (previous > 0 && char.IsWhiteSpace(source[previous - 1]))
                    previous--;

                changes[TextSpan.FromBounds(previous, start)] = previous == 0 ? ""
                    : source[previous - 1] == '{' ? "\r\n" : "\r\n\r\n";
            }

            changes[TextSpan.FromBounds(start, directive.SpanStart)] = indent;
        }

        return SourceText
            .From(source)
            .WithChanges(changes.Select(change => new TextChange(change.Key, change.Value)))
            .ToString()
            .TrimStart('\r', '\n')
            .TrimEnd('\r', '\n') + "\r\n";

        #endregion
    }

    private static string Title(string name, BlockSyntax block)
    {
        #region Describe the method's operation

        if (name == "Main")
            return "Configure and run application";

        if (name == "InitializeComponent")
            return "Initialize form controls and layout";

        if (name == "Execute" && block.Parent?.Parent is ClassDeclarationSyntax service)
            name = service.Identifier.ValueText.Replace("Service", "");

        var words = Regex.Replace(name, "(?<=[a-z0-9])(?=[A-Z])", " ").Replace('_', ' ').Trim();

        return words.Length == 0 ? "Execute operation" : char.ToUpperInvariant(words[0]) + words[1..];

        #endregion
    }
}
