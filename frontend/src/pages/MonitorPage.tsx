import { useEffect, useState } from "react";
import styled from "styled-components";
import { COLORS, SIZE, URLS } from "../lib/Constants";
import Top from "../components/monitorPage/subPage/Top";
import Host from "../components/monitorPage/subPage/Host";
import { Metric } from "../types/Monitor";
import { HubConnectionBuilder } from "@microsoft/signalr";
import { useNavigate } from "react-router-dom";

const monitorPages: string[] = ["Top", "Host"];

const MonitorFrame = styled.div`
    background: ${COLORS.DARK_BACKGROUND};
    color: ${COLORS.BRIGHT_FONT};
    height: 100vh;
`;
const MetricsFrame = styled.div`
    margin: auto;
    max-width: 600px;
`;
const ButtonFrame = styled.div`
    display: flex;
    justify-content: center;
    gap: 10px;

    @media (max-width: ${SIZE.MOBILE_LAYOUT_BREAKPOINT}) {
        padding-top: 20px;
        justify-content: center;
    }
    @media (min-width: ${SIZE.MOBILE_LAYOUT_BREAKPOINT}) {
        padding-top: 60px;
    }
`;
const Button = styled.button<{ $isSelected: boolean }>`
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
        <MonitorFrame>
            <ButtonFrame>
                <Button
                    type="button"
                    onClick={() => navigate("/")}
                    // aria-pressed={selectedPage === page}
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
            </MetricsFrame>
        </MonitorFrame>
    );
};

export default MonitorPage;