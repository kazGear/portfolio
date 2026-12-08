import { useEffect, useState } from "react";
import { HubConnectionBuilder } from "@microsoft/signalr";
import { URLS } from "../lib/Constants";

type MonitorMessage = {
    Message: string;
    ReceivedAt: string;
    Data: number;
};

const MonitorPage = () => {
    const [message, setMessage] = useState<MonitorMessage | null>(null);
    const [status, setStatus] = useState("Disconnected");

    useEffect(() => {
        const connection = new HubConnectionBuilder()
            .withUrl(URLS.RECEIVE_MONITOR_DATA)
            .withAutomaticReconnect()
            .build();

        connection.on("ReceiveMessage", (data: MonitorMessage) => {
            console.log(data);
            setMessage(data);
        });

        connection.onreconnecting(() => setStatus("Reconnecting"));
        connection.onreconnected(() => setStatus("Connected"));
        connection.onclose(() => setStatus("Disconnected"));

        const start = async () => {
            try {
                await connection.start();
                setStatus("Connected");
            } catch (err) {
                setStatus("Connection failed");
                throw new Error("Connection failed");
            }
        };

        void start();

        return () => {
            void connection.stop();
        };
    }, []);

    return (
        <div>
        <h2>SignalR Monitor Test</h2>
        <p>Status: {status}</p>

        {message && (
            <div>
            <p>{message.Message}</p>
            <p>{message.ReceivedAt}</p>
            <p>{message.Data}</p>
            </div>
        )}
        </div>
    );
};

export default MonitorPage;
