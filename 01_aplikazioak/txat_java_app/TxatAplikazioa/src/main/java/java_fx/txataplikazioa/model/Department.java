package java_fx.txataplikazioa.model;

import java.util.ArrayList;
import java.util.List;

/**
 * 1T Jatetxeko sail-kanal ofizialak eta Bertsio Irekiko gela publikoa.
 * Koloreak 1T Jatetxea Diseinu Sistemarekin (Italiar-Euskalduna) lerrokatuta daude.
 */
public enum Department {
    OROKORRA("OROKORRA", "Talde Orokorra", "Langile guztientzako abisu eta koordinazioa", "#881337"),
    ADMIN_KUDEATZAILEAK("ADMIN_KUDEATZAILEAK", "Admin / Kudeatzaileak", "Sistemak IT eta Zuzendaritza", "#4C0519"),
    ZERBITZARIAK("ZERBITZARIAK", "Zerbitzariak (Barra + Jantokia)", "Jantokiko eta barrako koordinazioa", "#0284C7"),
    SUKALDARIAK("SUKALDARIAK", "Sukaldariak", "Komandak, platerak eta alergenoak", "#C2410C"),
    BILTEGIKOAK("BILTEGIKOAK", "Biltegikoak", "Stock alertak eta hornitzaileak", "#15803D"),
    PUBLIKOA("PUBLIKOA", "Sareko Gela Irekia", "Konektatutako guztientzako gela irekia", "#15803D");

    private final String code;
    private final String displayName;
    private final String description;
    private final String accentColor;

    Department(String code, String displayName, String description, String accentColor) {
        this.code = code;
        this.displayName = displayName;
        this.description = description;
        this.accentColor = accentColor;
    }

    public String getCode() {
        return code;
    }

    public String getDisplayName() {
        return displayName;
    }

    public String getDescription() {
        return description;
    }

    public String getAccentColor() {
        return accentColor;
    }

    public static Department fromCode(String code) {
        if (code == null) {
            return null;
        }
        for (Department d : values()) {
            if (d.code.equalsIgnoreCase(code.trim())) {
                return d;
            }
        }
        return null;
    }

    /**
     * Erabiltzailearen rol eta sailaren arabera baimendutako 1T Jatetxea kanalak itzultzen ditu.
     */
    public static List<Department> allowedFor1T(String role, String department) {
        List<Department> list = new ArrayList<>();
        list.add(OROKORRA);

        String r = role == null ? "" : role.trim().toLowerCase();
        String s = department == null ? "" : department.trim().toLowerCase();

        boolean isAdminOrManager = r.equals("adminit") || r.equals("admin") || r.equals("kudeatzailea")
                || s.equals("sistemak_it") || s.equals("zuzendaritza");

        if (isAdminOrManager) {
            list.add(ADMIN_KUDEATZAILEAK);
            list.add(ZERBITZARIAK);
            list.add(SUKALDARIAK);
            list.add(BILTEGIKOAK);
            return list;
        }

        if (r.equals("zerbitzaria") || r.equals("barrakoa") || s.equals("jantokia") || s.equals("barra")) {
            list.add(ZERBITZARIAK);
        }
        if (r.equals("sukaldaria") || s.equals("sukaldea")) {
            list.add(SUKALDARIAK);
        }
        if (r.equals("biltegikoa") || s.equals("biltegia")) {
            list.add(BILTEGIKOAK);
        }

        return list;
    }
}
