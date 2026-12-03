package java_fx.txataplikazioa.util;

/**
 * Telefono zenbakiak, ostalari-helbideak eta portuak balidatzeko laguntzailea.
 */
public final class ValidationUtil {
    private ValidationUtil() {
    }

    public static String normalizePhone(String raw) {
        if (raw == null) {
            return "";
        }
        String cleaned = raw.replaceAll("[^0-9+]", "");
        if (cleaned.startsWith("+34") && cleaned.length() > 3) {
            cleaned = cleaned.substring(3);
        }
        return cleaned;
    }

    public static boolean isValidPhone(String raw) {
        String normalized = normalizePhone(raw);
        return normalized.matches("^[0-9]{6,15}$");
    }

    public static boolean isValidHost(String host) {
        return host != null && !host.isBlank() && host.trim().length() <= 253;
    }

    public static int parsePortOrDefault(String raw, int fallback) {
        if (raw == null || raw.isBlank()) {
            return fallback;
        }
        try {
            int p = Integer.parseInt(raw.trim());
            return (p >= 1 && p <= 65535) ? p : fallback;
        } catch (NumberFormatException ex) {
            return fallback;
        }
    }
}
