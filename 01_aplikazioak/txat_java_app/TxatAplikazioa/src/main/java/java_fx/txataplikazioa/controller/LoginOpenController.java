package java_fx.txataplikazioa.controller;

import java_fx.txataplikazioa.client.MessageListener;
import java_fx.txataplikazioa.client.TxatBezeroa;
import java_fx.txataplikazioa.protocol.Packet;
import java_fx.txataplikazioa.util.AvatarUtil;
import java_fx.txataplikazioa.util.SceneManager;
import java_fx.txataplikazioa.util.ValidationUtil;
import javafx.application.Platform;
import javafx.fxml.FXML;
import javafx.scene.control.Button;
import javafx.scene.control.Label;
import javafx.scene.control.TextField;
import org.kordamp.ikonli.fontawesome5.FontAwesomeSolid;
import org.kordamp.ikonli.javafx.FontIcon;

/**
 * Bertsio Irekiko (telefono zenbaki bidezko) saio-hasiera kontroladorea.
 */
public class LoginOpenController implements SceneManager.SceneAware {
    @FXML
    private Label serverTargetLabel;
    @FXML
    private TextField phoneField;
    @FXML
    private TextField displayNameField;
    @FXML
    private Label errorLabel;
    @FXML
    private Button loginButton;

    private SceneManager sceneManager;

    @FXML
    private void initialize() {
        FontIcon phoneIcon = new FontIcon(FontAwesomeSolid.PHONE_ALT);
        phoneIcon.setIconSize(14);
        phoneIcon.setStyle("-fx-icon-color: #ffffff;");
        loginButton.setGraphic(phoneIcon);
    }

    @Override
    public void setSceneManager(SceneManager sceneManager) {
        this.sceneManager = sceneManager;
        serverTargetLabel.setText("Zerbitzaria: " + sceneManager.getServerHost() + ":" + sceneManager.getServerPort());
    }

    @FXML
    private void onBack() {
        sceneManager.showModeSelect();
    }

    @FXML
    private void onLogin() {
        String rawPhone = phoneField.getText();
        String name = displayNameField.getText() == null ? "" : displayNameField.getText().trim();

        if (!ValidationUtil.isValidPhone(rawPhone)) {
            showError("Sartu baliozko telefono zenbaki bat (gutxienez 6 digitu, adib. 688112233).");
            return;
        }
        String normalized = ValidationUtil.normalizePhone(rawPhone);
        if (name.isEmpty()) {
            name = normalized;
        }
        String finalName = name;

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
                client.authenticateOpen(normalized, finalName, AvatarUtil.colorForKey(normalized));
            } catch (Exception ex) {
                Platform.runLater(() -> {
                    setLoading(false);
                    showError("Ezin izan da konektatu " + host + ":" + port + " zerbitzarira.");
                });
            }
        }, "Txat-LoginOpen");
        worker.setDaemon(true);
        worker.start();
    }

    private void setLoading(boolean loading) {
        loginButton.setDisable(loading);
        loginButton.setText(loading ? "Konektatzen..." : "Sartu Txat Irekian");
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
