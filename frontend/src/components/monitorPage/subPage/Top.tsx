import { Metric } from "../../../types/Monitor";
import CpuUsage from "../graph/CpuUsage";
import MemoryUsage from "../graph/MemoryUsage";
import styled from "styled-components";
import { SectionStack } from "../parts/Summary";
import WaitingForData from "../parts/WaitingForData";

const P = styled.p`
    text-align: left;
    margin-left: 15px;
`;

interface ArgProps {
    recentMetrics: Metric[][];
}

const Top = ({recentMetrics}: ArgProps) => {
    const lastMetrics = recentMetrics.at(-1);
    const metricsTypeCount = lastMetrics?.length;
    const lastCollectedAt = lastMetrics?.at(-1)?.collectedAt;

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
                <WaitingForData />
            }

            {(cpuMetricsCount > 0 || memoryMetricsCount > 0) && (
                <SectionStack>
                    {cpuMetricsCount > 0 && <CpuUsage recentMetrics={recentMetrics} />}
                    {memoryMetricsCount > 0 && <MemoryUsage recentMetrics={recentMetrics} />}
                </SectionStack>
            )}


        </div>
    )
};

export default Top;
