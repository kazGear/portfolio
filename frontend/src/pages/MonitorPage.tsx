import { useEffect, useState } from "react";
import { HubConnectionBuilder } from "@microsoft/signalr";
import { COLORS, URLS } from "../lib/Constants";
import { Metric } from "../types/Monitor";

const MonitorPage = () => {
    const [metrics, setMetrics] = useState<Metric[]>([]);

    useEffect(() => {
        const connection = new HubConnectionBuilder()
            .withUrl(URLS.RECEIVE_MONITOR)
            .withAutomaticReconnect()
            .build();

        connection.on("ReceiveMetric", (metrics: Metric[]) => {
            setMetrics(metrics);
        });

        const start = async () => {
            try {
                await connection.start();
            } catch (err) {
                throw new Error("Connection failed");
            }
        };

        void start();

        return () => {
            void connection.stop();
        };
    }, []);

    return (
        <div style={{background: COLORS.DARK_BACKGROUND, color: COLORS.BRIGHT_FONT, height: "100vh"}}>
            <div>
                <div>
                    <span>Monitor Test</span><br/>
                </div>

                {
                    metrics.map(metric =>
                        <div key={metric.category + "_" + metric.metricName + "_" + metric.instanceId + "_" + metric.value}>
                            <p>{metric.metricName}-{metric.instanceId}-{metric.value}</p>
                        </div>
                    )
                }
            </div>
        </div>
    );
};

export default MonitorPage;
