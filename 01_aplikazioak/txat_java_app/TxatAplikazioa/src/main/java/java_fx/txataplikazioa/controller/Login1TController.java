package java_fx.txataplikazioa.controller;

import java_fx.txataplikazioa.client.MessageListener;
import java_fx.txataplikazioa.client.TxatBezeroa;
import java_fx.txataplikazioa.protocol.Packet;
import java_fx.txataplikazioa.util.SceneManager;
import javafx.application.Platform;
import javafx.collections.FXCollections;
import javafx.fxml.FXML;
import javafx.scene.control.Button;
import javafx.scene.control.ComboBox;
import javafx.scene.control.Label;
import javafx.scene.control.PasswordField;
import javafx.scene.control.TextField;
import org.kordamp.ikonli.fontawesome5.FontAwesomeSolid;
import org.kordamp.ikonli.javafx.FontIcon;

import java.util.LinkedHashMap;
import java.util.Map;

/**
 * 1T Jatetxeko langileen saio-hasiera kontroladorea (erabiltzailea + pasahitza edo 4 digituko PINa).
 */
public class Login1TController implements SceneManager.SceneAware {
    @FXML
    private Label serverTargetLabel;
    @FXML
    private ComboBox<String> demoEmployeeCombo;
    @FXML
    private TextField usernameField;
    @FXML
    private PasswordField passwordField;
    @FXML
    private Label errorLabel;
    @FXML
    private Button loginButton;

    private SceneManager sceneManager;
    private final Map<String, String[]> demoAccounts = new LinkedHashMap<>();

    @FXML
    private void initialize() {
        FontIcon lockIcon = new FontIcon(FontAwesomeSolid.SIGN_IN_ALT);
        lockIcon.setIconSize(14);
        lockIcon.setStyle("-fx-icon-color: #ffffff;");
        loginButton.setGraphic(lockIcon);

        demoAccounts.put("Ander Urien (AdminIT) — anderu / 0001", new String[]{"anderu", "0001"});
        demoAccounts.put("Joseba Ramos (Kudeatzailea) — joseba_r_zuz / 5002", new String[]{"joseba_r_zuz", "5002"});
        demoAccounts.put("Ainhoa Goikoetxea (Sukaldaria) — ainhoa_chef / 3001", new String[]{"ainhoa_chef", "3001"});
        demoAccounts.put("Eneko Otegi (Sukaldaria) — eneko_suk / 3002", new String[]{"eneko_suk", "3002"});
        demoAccounts.put("Mikel Arregi (Zerbitzaria) — mikel_zerb / 1001", new String[]{"mikel_zerb", "1001"});
        demoAccounts.put("Maite Zabaleta (Zerbitzaria) — maite_zerb / 1002", new String[]{"maite_zerb", "1002"});
        demoAccounts.put("Gorka Mendizabal (Barrakoa) — gorka_barra / 2001", new String[]{"gorka_barra", "2001"});
        demoAccounts.put("Kepa Aldasoro (Biltegikoa) — kepa_biltegi / 4001", new String[]{"kepa_biltegi", "4001"});

        demoEmployeeCombo.setItems(FXCollections.observableArrayList(demoAccounts.keySet()));
    }

    @Override
    public void setSceneManager(SceneManager sceneManager) {
        this.sceneManager = sceneManager;
        serverTargetLabel.setText("Zerbitzaria: " + sceneManager.getServerHost() + ":" + sceneManager.getServerPort());
    }

    @FXML
    private void onDemoEmployeeSelected() {
        String selected = demoEmployeeCombo.getValue();
        if (selected != null && demoAccounts.containsKey(selected)) {
            String[] creds = demoAccounts.get(selected);
            usernameField.setText(creds[0]);
            passwordField.setText(creds[1]);
            hideError();
        }
    }

    @FXML
    private void onBack() {
        sceneManager.showModeSelect();
    }

    @FXML
    private void onLogin() {
        String username = usernameField.getText() == null ? "" : usernameField.getText().trim();
        String password = passwordField.getText() == null ? "" : passwordField.getText().trim();

        if (username.isEmpty() || password.isEmpty()) {
            showError("Sartu erabiltzailea eta pasahitza (edo 4 digituko PINa).");
            return;
        }

        hideError();
        setLoading(true);

        String host = sceneManager.getServerHost();
        int port = sceneManager.getServerPort();

        TxatBezeroa client = new TxatBezeroa();
        client.setListener(new MessageListener() {
            @Override
            public void onAuthSuccess(Packet packet) {
                Platform.runLater(() -> sceneManager.showChatMain(client, packet));
            }

            @Override
            public void onAuthError(String reason) {
                client.disconnect();
                Platform.runLater(() -> {
                    setLoading(false);
                    showError(reason);
                });
            }

            @Override
            public void onDisconnected(String reason) {
                Platform.runLater(() -> {
                    setLoading(false);
                    showError(reason);
                });
            }
        });

        Thread worker = new Thread(() -> {
            try {
                client.connect(host, port);
                client.authenticate1T(username, password);
            } catch (Exception ex) {
                Platform.runLater(() -> {
                    setLoading(false);
                    showError("Ezin izan da konektatu " + host + ":" + port + " zerbitzarira. Ziurtatu zerbitzaria martxan dagoela.");
                });
            }
        }, "Txat-Login1T");
        worker.setDaemon(true);
        worker.start();
    }

    private void setLoading(boolean loading) {
        loginButton.setDisable(loading);
        loginButton.setText(loading ? "Konektatzen..." : "Konektatu 1T Txatera");
    }

    private void showError(String msg) {
        errorLabel.setText(msg);
        errorLabel.setVisible(true);
        errorLabel.setManaged(true);
    }

    private void hideError() {
        errorLabel.setVisible(false);
        errorLabel.setManaged(false);
    }
}
