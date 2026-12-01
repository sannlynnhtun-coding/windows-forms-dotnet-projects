import com.healthmarketscience.jackcess.DatabaseBuilder;
import com.healthmarketscience.jackcess.DateTimeType;
import com.healthmarketscience.jackcess.crypt.CryptCodecProvider;

import java.nio.file.Path;
import java.nio.charset.StandardCharsets;
import java.io.PrintWriter;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.HexFormat;
import java.util.stream.Collectors;

class ExportEstateAccess {
    private static final DateTimeFormatter DATE_TIME = DateTimeFormatter.ofPattern("uuuu-MM-dd HH:mm:ss.SSS");
    public static void main(String[] args) throws Exception {
        var source = new DatabaseBuilder(Path.of(args[0])).setReadOnly(true);
        source.setCodecProvider(new CryptCodecProvider(System.getenv("REAL_ESTATE_ACCESS_PASSWORD")));

        try (var db = source.open(); var output = new PrintWriter(System.out, false, StandardCharsets.UTF_8)) {
            db.setDateTimeType(DateTimeType.LOCAL_DATE_TIME);

            for (var name : db.getTableNames()) {
                var table = db.getTable(name);
                var primary = table.getIndexes().stream().filter(index -> index.isPrimaryKey()).findFirst().orElse(null);
                var primaryColumns = primary == null
                    ? java.util.List.<String>of()
                    : primary.getColumns().stream().map(column -> column.getName()).toList();
                var definitions = new java.util.ArrayList<String>();

                for (var column : table.getColumns()) {
                    var type = switch (column.getType()) {
                        case BOOLEAN, BYTE, INT, LONG, BIG_INT -> "INTEGER";
                        case DOUBLE, FLOAT -> "REAL";
                        case MONEY, NUMERIC -> "NUMERIC";
                        case TEXT, MEMO, GUID -> "TEXT COLLATE NOCASE";
                        case SHORT_DATE_TIME -> "TEXT";
                        case BINARY, OLE -> "BLOB";
                        default -> throw new IllegalArgumentException("Unsupported Access type: " + column.getType());
                    };
                    var definition = identifier(column.getName()) + " " + type;

                    if (primaryColumns.size() == 1 && primaryColumns.contains(column.getName())) {
                        definition += " PRIMARY KEY";
                        if (column.isAutoNumber()) definition += " AUTOINCREMENT";
                    }

                    definitions.add(definition);
                }

                if (primaryColumns.size() > 1)
                    definitions.add("PRIMARY KEY (" + primaryColumns.stream().map(ExportEstateAccess::identifier)
                        .collect(Collectors.joining(",")) + ")");

                output.println("CREATE TABLE " + identifier(name) + "(" + String.join(",", definitions) + ");");

                for (var index : table.getIndexes()) {
                    if (!index.isUnique() || index.isPrimaryKey()) continue;

                    var keys = index.getColumns().stream().map(column -> identifier(column.getName()))
                        .collect(Collectors.joining(","));
                    output.println("CREATE UNIQUE INDEX " + identifier(name + "_" + index.getName())
                        + " ON " + identifier(name) + "(" + keys + ");");
                }

                var columns = table.getColumns().stream().map(column -> column.getName()).toList();
                var names = columns.stream().map(ExportEstateAccess::identifier).collect(Collectors.joining(","));

                for (var row : table) {
                    var values = columns.stream().map(column -> literal(row.get(column))).collect(Collectors.joining(","));
                    output.println("INSERT INTO " + identifier(name) + "(" + names + ") VALUES (" + values + ");");
                }
            }
        }
    }

    private static String identifier(String value) {
        return "\"" + value.replace("\"", "\"\"") + "\"";
    }

    private static String literal(Object value) {
        if (value == null) return "NULL";
        if (value instanceof Number) return value.toString();
        if (value instanceof Boolean flag) return flag ? "1" : "0";
        if (value instanceof byte[] bytes) return "X'" + HexFormat.of().formatHex(bytes) + "'";

        var text = value instanceof LocalDateTime date ? DATE_TIME.format(date) : value.toString();
        if (text.indexOf('\0') >= 0)
            return "CAST(X'" + HexFormat.of().formatHex(text.getBytes(StandardCharsets.UTF_8)) + "' AS TEXT)";

        return "'" + text.replace("'", "''") + "'";
    }
}
