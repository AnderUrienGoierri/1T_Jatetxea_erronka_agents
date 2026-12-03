package java_fx.txataplikazioa.protocol;

import com.google.gson.Gson;
import com.google.gson.GsonBuilder;
import com.google.gson.JsonSyntaxException;

/**
 * Gson oinarritutako NDJSON (lerro bakarreko JSON) kodeatzailea eta deskodeatzailea.
 */
public final class JsonCodec {
    private static final Gson GSON = new GsonBuilder()
            .disableHtmlEscaping()
            .create();

    private JsonCodec() {
    }

    public static String encode(Packet packet) {
        return GSON.toJson(packet).replace("\r", "").replace("\n", "");
    }

    public static Packet decode(String line) {
        if (line == null || line.isBlank()) {
            return null;
        }
        try {
            return GSON.fromJson(line.trim(), Packet.class);
        } catch (JsonSyntaxException ex) {
            return null;
        }
    }

    public static Gson gson() {
        return GSON;
    }
}
