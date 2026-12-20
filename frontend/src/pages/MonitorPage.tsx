import { useEffect, useState } from "react";
import styled from "styled-components";
import { COLORS, SIZE, URLS } from "../lib/Constants";
import Top from "../components/monitorPage/subPage/Top";
import Host from "../components/monitorPage/subPage/Host";
import Process from "../components/monitorPage/subPage/Process";
import Monitor from "../components/monitorPage/subPage/Monitor";
import Database from "../components/monitorPage/subPage/Database";
import Docker from "../components/monitorPage/subPage/Docker";
import { Metric } from "../types/Monitor";
import { HubConnectionBuilder } from "@microsoft/signalr";
import { useNavigate } from "react-router-dom";

const monitorPages: string[] = ["Top", "Host", "Process", "Self", "Database", "Docker"];

const MonitorFrame = styled.div`
    background: ${COLORS.DARK_BACKGROUND};
    color: ${COLORS.BRIGHT_FONT};
    min-height: 100vh;
`;
const MetricsFrame = styled.div`
    margin: auto;
    max-width: 600px;
`;
const ButtonFrame = styled.div`
    display: flex;
    flex-wrap: wrap;
    justify-content: center;
    gap: 10px;
    padding-top: 60px;

    @media (max-width: ${SIZE.MOBILE_LAYOUT_BREAKPOINT}) {
        box-sizing: border-box;
        max-width: 100%;
        flex-wrap: nowrap;
        justify-content: flex-start;
        justify-content: safe center;
        overflow-x: auto;
        padding: 15px 12px 4px;
    }
`;
const Button = styled.button<{ $isSelected: boolean }>`
    flex-shrink: 0;
    background-color: ${({ $isSelected }) =>
        $isSelected ? COLORS.BUTTON : COLORS.DARK_BACKGROUND
    };
    color: ${({ $isSelected }) =>
        $isSelected ? COLORS.DARK_BACKGROUND : COLORS.BRIGHT_FONT
    };
    border: 1px solid ${COLORS.BUTTON};
    cursor: pointer;
    padding: 8px 16px;
    white-space: nowrap;
`;

const MonitorPage = () => {
    const [selectedPage, setSelectedPage] = useState<string>("Top");
    const [recentMetrics, setRecentMetrics] = useState<Metric[][]>([]);

    const navigate = useNavigate();

    useEffect(() => {
        const connection = new HubConnectionBuilder()
            .withUrl(URLS.RECEIVE_MONITOR)
            .withAutomaticReconnect()
            .build();

        connection.on("ReceiveMetric", (metrics: Metric[]) => {
            // 新しい指標のみ保持する
            setRecentMetrics(previous => [...previous, metrics].slice(-30));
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
        <MonitorFrame>
            <ButtonFrame>
                <Button
                    type="button"
                    onClick={() => navigate("/")}
                    $isSelected={false}
                >
                    戻る
                </Button>
                {monitorPages.map(page =>
                    <Button
                        key={page}
                        type="button"
                        onClick={() => setSelectedPage(page)}
                        aria-pressed={selectedPage === page}
                        $isSelected={selectedPage === page}
                    >
                        {page}
                    </Button>
                )}
            </ButtonFrame>

            <MetricsFrame>
                {selectedPage === "Top" && <Top recentMetrics={recentMetrics}/>}
                {selectedPage === "Host" && <Host recentMetrics={recentMetrics}/>}
                {selectedPage === "Process" && <Process recentMetrics={recentMetrics}/>}
                {selectedPage === "Self" && <Monitor recentMetrics={recentMetrics}/>}
                {selectedPage === "Database" && <Database recentMetrics={recentMetrics}/>}
                {selectedPage === "Docker" && <Docker recentMetrics={recentMetrics}/>}
            </MetricsFrame>
        </MonitorFrame>
    );
};

export default MonitorPage;
