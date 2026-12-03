package java_fx.txataplikazioa;

import java_fx.txataplikazioa.client.MessageListener;
import java_fx.txataplikazioa.client.TxatBezeroa;
import java_fx.txataplikazioa.model.ChatMessage;
import java_fx.txataplikazioa.model.Department;
import java_fx.txataplikazioa.protocol.Packet;
import java_fx.txataplikazioa.server.TxatZerbitzaria;
import org.junit.jupiter.api.AfterEach;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;

import java.io.IOException;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicReference;

import static org.junit.jupiter.api.Assertions.*;

class TxatSocketIntegrationTest {
    private TxatZerbitzaria server;
    private int port;

    @BeforeEach
    void setUp() throws IOException {
        server = new TxatZerbitzaria("127.0.0.1", 0, msg -> {});
        server.start();
        port = server.getActualPort();
    }

    @AfterEach
    void tearDown() {
        if (server != null) {
            server.stop();
        }
    }

    @Test
    void test1TGroupAndPrivateMessaging() throws Exception {
        TxatBezeroa chef = new TxatBezeroa();
        TxatBezeroa waiter = new TxatBezeroa();

        CountDownLatch chefAuth = new CountDownLatch(1);
        CountDownLatch waiterAuth = new CountDownLatch(1);
        CountDownLatch groupReceived = new CountDownLatch(1);
        CountDownLatch privateReceived = new CountDownLatch(1);

        AtomicReference<Packet> chefAuthPacket = new AtomicReference<>();
        AtomicReference<ChatMessage> waiterGroupMsg = new AtomicReference<>();
        AtomicReference<ChatMessage> chefPrivateMsg = new AtomicReference<>();

        chef.setListener(new MessageListener() {
            @Override
            public void onAuthSuccess(Packet packet) {
                chefAuthPacket.set(packet);
                chefAuth.countDown();
            }

            @Override
            public void onMessageReceived(ChatMessage message) {
                if (message.isPrivateMessage() && "Mikel Arregi".equals(message.getSenderName())) {
                    chefPrivateMsg.set(message);
                    privateReceived.countDown();
                }
            }
        });

        waiter.setListener(new MessageListener() {
            @Override
            public void onAuthSuccess(Packet packet) {
                waiterAuth.countDown();
            }

            @Override
            public void onMessageReceived(ChatMessage message) {
                if (!message.isPrivateMessage() && Department.OROKORRA.getCode().equals(message.getRoomId())) {
                    waiterGroupMsg.set(message);
                    groupReceived.countDown();
                }
            }
        });

        chef.connect("127.0.0.1", port);
        chef.authenticate1T("ainhoa_chef", "3001");

        waiter.connect("127.0.0.1", port);
        waiter.authenticate1T("mikel_zerb", "1001");

        assertTrue(chefAuth.await(5, TimeUnit.SECONDS), "Ainhoa autentifikatu behar zen");
        assertTrue(waiterAuth.await(5, TimeUnit.SECONDS), "Mikel autentifikatu behar zen");

        assertTrue(chefAuthPacket.get().getAllowedRooms().contains(Department.OROKORRA.getCode()));
        assertTrue(chefAuthPacket.get().getAllowedRooms().contains(Department.SUKALDARIAK.getCode()));
        assertFalse(chefAuthPacket.get().getAllowedRooms().contains(Department.BILTEGIKOAK.getCode()));

        chef.sendGroupMessage(Department.OROKORRA.getCode(), "3. mahaiko txuleta prest dago!");
        assertTrue(groupReceived.await(5, TimeUnit.SECONDS), "Mikelek talde-mezua jaso behar zuen");
        assertEquals("3. mahaiko txuleta prest dago!", waiterGroupMsg.get().getContent());

        waiter.sendPrivateMessage("ainhoa_chef", "Banoa berehala hartzera!");
        assertTrue(privateReceived.await(5, TimeUnit.SECONDS), "Ainhoak 1-1 mezu pribatua jaso behar zuen");
        assertEquals("Banoa berehala hartzera!", chefPrivateMsg.get().getContent());

        chef.disconnect();
        waiter.disconnect();
    }

    @Test
    void testOpenModePhoneToPhoneChat() throws Exception {
        TxatBezeroa userA = new TxatBezeroa();
        TxatBezeroa userB = new TxatBezeroa();

        CountDownLatch authA = new CountDownLatch(1);
        CountDownLatch authB = new CountDownLatch(1);
        CountDownLatch msgReceived = new CountDownLatch(1);
        AtomicReference<ChatMessage> received = new AtomicReference<>();

        userA.setListener(new MessageListener() {
            @Override
            public void onAuthSuccess(Packet packet) {
                authA.countDown();
            }
        });

        userB.setListener(new MessageListener() {
            @Override
            public void onAuthSuccess(Packet packet) {
                authB.countDown();
            }

            @Override
            public void onMessageReceived(ChatMessage message) {
                if (message.isPrivateMessage()) {
                    received.set(message);
                    msgReceived.countDown();
                }
            }
        });

        userA.connect("127.0.0.1", port);
        userA.authenticateOpen("+34 688 11 22 33", "Ane", "#15803D");

        userB.connect("127.0.0.1", port);
        userB.authenticateOpen("677223344", "Jon", "#0284C7");

        assertTrue(authA.await(5, TimeUnit.SECONDS));
        assertTrue(authB.await(5, TimeUnit.SECONDS));

        userA.sendPrivateMessage("677223344", "Kaixo Jon, zer moduz?");
        assertTrue(msgReceived.await(5, TimeUnit.SECONDS));
        assertEquals("Kaixo Jon, zer moduz?", received.get().getContent());

        userA.disconnect();
        userB.disconnect();
    }
}
