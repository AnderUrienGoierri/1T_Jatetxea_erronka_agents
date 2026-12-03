package java_fx.txataplikazioa.model;

/**
 * Aplikazioaren bi funtzionamendu moduak:
 * - JATETXEA_1T: 1T Jatetxea barne komunikazio korporatiboa (langileak, sailak, 1-1).
 * - OPEN: Sareko txat irekia (WhatsApp estilokoa, telefono zenbakiarekin).
 */
public enum AppMode {
    JATETXEA_1T("1T Jatetxea Barne Txata"),
    OPEN("Txat Irekia (Sare Lokala)");

    private final String displayName;

    AppMode(String displayName) {
        this.displayName = displayName;
    }

    public String getDisplayName() {
        return displayName;
    }
}
