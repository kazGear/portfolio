import { Metric } from "../../../types/Monitor";
import { useEffect, useState } from "react";
import CpuUsage from "../graph/CpuUsage";
import MemoryUsage from "../graph/MemoryUsage";
import styled from "styled-components";

const P = styled.p`
    text-align: left;
    margin-left: 15px;
`;

interface ArgProps {
    recentMetrics: Metric[][];
}

const Top = ({recentMetrics}: ArgProps) => {
    const [metricsTypeCount, setMetricsTypeCount] = useState<number | undefined>(undefined);
    const [lastCollectedAt, setLastCollectedAt] = useState<string | undefined>(undefined);

    useEffect(() => {
        const lastMetrics = recentMetrics?.pop();
        setMetricsTypeCount(lastMetrics?.length);
        setLastCollectedAt(lastMetrics?.pop()?.collectedAt);
    }, [recentMetrics]);

    const date = new Date(lastCollectedAt ?? "");
    const datetime = `${date.toLocaleDateString()} ${date.toLocaleTimeString()}`;

    const cpuMetricsCount = recentMetrics.flat().filter(metric => metric.category === "cpu").length
    const memoryMetricsCount = recentMetrics.flat().filter(metric => metric.category === "memory").length

    return (
        <div>
            { recentMetrics.length !== 0 ?
                <div>
                    <div>
                        <P>受信指標：{metricsTypeCount} 種類</P>
                    </div>
                    <div>
                        <P>指標の収集日時：{datetime}</P>
                    </div>
                </div>
                :
                <p style={{ paddingLeft: "20px" }}>データ取得中...</p>
            }

            { cpuMetricsCount > 0 ?
                <div>
                    <CpuUsage recentMetrics={recentMetrics} />
                </div>
                : null
            }
            { memoryMetricsCount > 0 ?
                <div>
                    <MemoryUsage recentMetrics={recentMetrics} />
                </div>
                : null
            }


        </div>
    )
};

export default Top;
