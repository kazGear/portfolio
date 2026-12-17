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

    return (
        <div>
            <div>
                <P>受信指標：{metricsTypeCount} 種類</P>
            </div>
            <div>
                <P>指標の収集日時：{datetime}</P>
            </div>

            <div>
                <CpuUsage recentMetrics={recentMetrics} />
            </div>
            <div>
                <MemoryUsage recentMetrics={recentMetrics} />
            </div>


        </div>
    )
};

export default Top;
