module java_fx.txataplikazioa {
    requires transitive javafx.controls;
    requires transitive javafx.graphics;
    requires javafx.fxml;
    requires transitive java.sql;

    requires org.kordamp.ikonli.javafx;
    requires org.kordamp.ikonli.fontawesome5;
    requires transitive com.google.gson;
    requires jbcrypt;

    opens java_fx.txataplikazioa to javafx.fxml;
    opens java_fx.txataplikazioa.controller to javafx.fxml;
    opens java_fx.txataplikazioa.model to com.google.gson, javafx.base;
    opens java_fx.txataplikazioa.protocol to com.google.gson;

    exports java_fx.txataplikazioa;
    exports java_fx.txataplikazioa.model;
    exports java_fx.txataplikazioa.protocol;
    exports java_fx.txataplikazioa.server;
    exports java_fx.txataplikazioa.client;
    exports java_fx.txataplikazioa.service;
    exports java_fx.txataplikazioa.controller;
    exports java_fx.txataplikazioa.util;
}
