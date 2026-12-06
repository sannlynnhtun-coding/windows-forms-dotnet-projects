namespace WarehouseControl.Shared.Presentation;

internal sealed class ReviewMovementForm : Form
{
    internal ReviewMovementForm(MovementReview movement)
    {
        #region Show the affected bins and explicit confirmation

        var caption = $"Review {DocklineUi.Kind(movement.Kind).ToLowerInvariant()}";

        DocklineUi.Theme(this, caption, new(524, 320));

        MinimumSize = new Size(438, 315);

        var body = DocklineUi.Stack(card: true);

        DocklineUi.AddRow(body, DocklineUi.Text(caption, 26, true));

        DocklineUi.AddRow(body, DocklineUi.Text($"{movement.Product} · {movement.Draft.Sku}", color: DocklineUi.Muted));

        var grid = DocklineUi.Grid("Movement balance changes", ("Location", 40), ("Before", 30), ("After", 30));

        DocklineUi.RightAlign(grid, 1, 2);

        foreach (var change in movement.Changes)
        {
            DocklineUi.Row(
                grid,
                null,
                change.Bin,
                DocklineUi.Number(change.Before),
                DocklineUi.Number(change.After));
        }

        DocklineUi.AddRow(body, grid, SizeType.Percent, 100);

        if (!movement.Draft.Reference.IsNullOrEmpty() && movement.Kind != MovementKind.Count)
            DocklineUi.AddRow(body, DocklineUi.Text($"Reference  {movement.Draft.Reference.Trim()}"));

        if (movement.Kind == MovementKind.Count)
        {
            var reason = DocklineUi.Text($"Reason  {movement.Draft.Reason.Trim()}");
            reason.MaximumSize = new Size(475, 0);

            DocklineUi.AddRow(body, reason);
        }

        var buttonText = movement.Kind == MovementKind.Count ? "Post adjustment" : $"Post {DocklineUi
            .Kind(
            movement.Kind)
            .ToLowerInvariant()}";
        var post = DocklineUi.Button(buttonText, primary: true);
        var back = DocklineUi.Button("Back");

        post.DialogResult = DialogResult.OK;

        back.DialogResult = DialogResult.Cancel;

        AcceptButton = post;

        CancelButton = back;

        DocklineUi.AddRow(body, DocklineUi.Actions(back, post));

        Controls.Add(body);

        #endregion
    }
}
