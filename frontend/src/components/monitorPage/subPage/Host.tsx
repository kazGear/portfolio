import styled from "styled-components";
import { Metric } from "../../../types/Monitor";
import CpuUsage from "../graph/CpuUsage";
import MemoryUsage from "../graph/MemoryUsage";
import DiskUsage from "../graph/DiskUsage";
import SwapUsage from "../graph/SwapUsage";
import NetworkReceived from "../graph/NetworkReceived";
import NetworkSent from "../graph/NetworkSent";
import { GraphArea } from "../parts/Graph";
import { SectionStack } from "../parts/Summary";
import WaitingForData from "../parts/WaitingForData";

const GraphDiv = styled(SectionStack)`
    grid-template-columns: repeat(2, minmax(0, 1fr));

    ${GraphArea} {
        height: 135px;
    }
`;

interface ArgProps {
    recentMetrics: Metric[][];
}

const Host = ({recentMetrics}: ArgProps) => {

    const cpuMetricsCount = recentMetrics.flat().filter(metric => metric.category === "cpu").length;
    const memoryMetricsCount = recentMetrics.flat().filter(metric => metric.category === "memory").length;
    const diskMetricsCount = recentMetrics.flat().filter(metric => metric.category === "disk").length;
    const swapMetricsCount = recentMetrics.flat().filter(metric => metric.category === "swap").length;
    const networkMetricsCount = recentMetrics.flat().filter(metric => metric.category === "network").length;

    return (
        <div>
            { recentMetrics.length > 0 ?
                <GraphDiv>
                    { cpuMetricsCount > 0 ? <CpuUsage recentMetrics={recentMetrics}/> : null }
                    { memoryMetricsCount > 0 ? <MemoryUsage recentMetrics={recentMetrics}/> : null }
                    { diskMetricsCount > 0 ? <DiskUsage recentMetrics={recentMetrics}/> : null }
                    { swapMetricsCount > 0 ? <SwapUsage recentMetrics={recentMetrics}/> : null }
                    { networkMetricsCount > 0 ? <NetworkReceived recentMetrics={recentMetrics}/> : null }
                    { networkMetricsCount > 0 ? <NetworkSent recentMetrics={recentMetrics}/> : null }
                </GraphDiv>
                : <WaitingForData />
            }
        </div>

    )
};

export default Host;
