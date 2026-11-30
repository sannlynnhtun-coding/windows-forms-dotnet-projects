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

class ExportBakeryAccess {
    private static final DateTimeFormatter DATE_TIME = DateTimeFormatter.ofPattern("uuuu-MM-dd HH:mm:ss.SSS");
    private static final String[] TABLES = {
        "tblAutonumber", "tblProductInfo", "tblStockIn", "tblStockOut", "tblUser"
    };

    public static void main(String[] args) throws Exception {
        var source = new DatabaseBuilder(Path.of(args[0])).setReadOnly(true);
        source.setCodecProvider(new CryptCodecProvider(System.getenv("BAKERY_ACCESS_PASSWORD")));

        try (var db = source.open(); var output = new PrintWriter(System.out, false, StandardCharsets.UTF_8)) {
            db.setDateTimeType(DateTimeType.LOCAL_DATE_TIME);

            for (var name : TABLES) {
                var table = db.getTable(name);
                var columns = table.getColumns().stream().map(column -> column.getName()).toList();
                var names = columns.stream().map(ExportBakeryAccess::identifier).collect(Collectors.joining(","));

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
