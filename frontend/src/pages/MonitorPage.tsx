import { useEffect, useState } from "react";
import { HubConnectionBuilder } from "@microsoft/signalr";
import { URLS } from "../lib/Constants";

type Metric = {
    Message: string;
    ReceivedAt: string;
    Data?: string;
};

type Event = {
    Message: string;
    ReceivedAt: string;
    Data?: string;
};

const MonitorPage = () => {
    const [metric, setMetric] = useState<Metric | null>(null);
    const [event, setEvent] = useState<Event | null>(null);
    const [status, setStatus] = useState("Disconnected");

    useEffect(() => {
        const connection = new HubConnectionBuilder()
            .withUrl(URLS.RECEIVE_MONITOR)
            .withAutomaticReconnect()
            .build();

        connection.on("ReceiveSystemMetric", (data: Metric) => {
            console.log(data);
            setMetric(data);
        });

        connection.on("ReceiveEvent", (data: Event) => {
            console.log(data);
            setEvent(data);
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

        {metric && (
            <div>
                <p>{metric.Message}</p>
                <p>{metric.ReceivedAt}</p>
                <p>{metric.Data}</p>
            </div>
        )}
        {event && (
            <div>
                <p>{event.Message}</p>
                <p>{event.ReceivedAt}</p>
                <p>{event.Data}</p>
            </div>
        )}
        </div>
    );
};

export default MonitorPage;
