import { useEffect, useState } from "react";
import styled from "styled-components";
import { COLORS, SIZE, URLS } from "../lib/Constants";
import Top from "../components/monitorPage/subPage/Top";
import System from "../components/monitorPage/subPage/Host";
import Process from "../components/monitorPage/subPage/Process";
import Database from "../components/monitorPage/subPage/Database";
import { Metric } from "../types/Monitor";
import { HubConnectionBuilder } from "@microsoft/signalr";

type MonitorPageName = "Top" | "System" | "Process" | "Database";

const monitorPages: MonitorPageName[] = ["Top", "System", "Process", "Database"];

const Button = styled.button<{ $isSelected: boolean }>`
    background-color: ${({ $isSelected }) =>
        $isSelected ? COLORS.ACCENT_FONT_GREEN : COLORS.DARK_BACKGROUND
    };
    color: ${({ $isSelected }) =>
        $isSelected ? COLORS.DARK_BACKGROUND : COLORS.BRIGHT_FONT
    };
    border: 1px solid ${COLORS.ACCENT_FONT_GREEN};
    cursor: pointer;
    padding: 8px 16px;
    white-space: nowrap;
`;

const ButtonFrame = styled.div`
    display: flex;
    gap: 10px;

    @media (max-width: ${SIZE.MOBILE_LAYOUT_BREAKPOINT}) {
        padding: 10px;
        justify-content: center;
    }
`;

const MonitorPage = () => {
    const [selectedPage, setSelectedPage] = useState<MonitorPageName>("Top");
    const [recentMetrics, setRecentMetrics] = useState<Metric[][]>([]);

    useEffect(() => {
        const connection = new HubConnectionBuilder()
            .withUrl(URLS.RECEIVE_MONITOR)
            .withAutomaticReconnect()
            .build();

        connection.on("ReceiveMetric", (metrics: Metric[]) => {
            // 新しい指標のみ保持する
            recentMetrics.push(metrics);
            if (recentMetrics.length > 10) {
                // 古い指標を削除
                recentMetrics.shift();
            }
            setRecentMetrics([...recentMetrics]);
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
        <div style={{ background: COLORS.DARK_BACKGROUND, color: COLORS.BRIGHT_FONT, minHeight: "100vh" }}>
            <ButtonFrame>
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

            <div>
                {selectedPage === "Top" && <Top recentMetrics={recentMetrics}/>}
                {selectedPage === "System" && <System recentMetrics={recentMetrics}/>}
                {selectedPage === "Process" && <Process />}
                {selectedPage === "Database" && <Database />}
            </div>
        </div>
    );
};

export default MonitorPage;