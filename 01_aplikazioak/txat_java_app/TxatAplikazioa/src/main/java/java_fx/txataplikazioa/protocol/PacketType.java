package java_fx.txataplikazioa.protocol;

/**
 * TCP NDJSON protokoloko pakete motak.
 * Edozein plataformatatik (JavaFX, C# TPV, Android PDA/TV, Flutter) erraz inplementatzeko estandarra.
 */
public enum PacketType {
    AUTH_OPEN,
    AUTH_1T,
    AUTH_OK,
    AUTH_ERROR,
    MSG_GROUP,
    MSG_PRIVATE,
    USER_LIST,
    HISTORY_REQ,
    HISTORY_RES,
    TYPING,
    READ_RECEIPT,
    SYSTEM_NOTICE,
    PING,
    PONG,
    DISCONNECT
}
