import styled from "styled-components";
import { Metric } from "../../../types/Monitor";
import CpuUsage from "../graph/CpuUsage";
import MemoryUsage from "../graph/MemoryUsage";
import DiskUsage from "../graph/DiskUsage";
import SwapUsage from "../graph/SwapUsage";

const GraphDiv = styled.div`
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    width: 95%;
    margin: auto;
`;

interface ArgProps {
    recentMetrics: Metric[][];
}

const System = ({recentMetrics}: ArgProps) => {
    return (
        <div>
            <GraphDiv>
                <CpuUsage recentMetrics={recentMetrics}/>
                <MemoryUsage recentMetrics={recentMetrics}/>
                <DiskUsage recentMetrics={recentMetrics}/>
                <SwapUsage recentMetrics={recentMetrics}/>
            </GraphDiv>
        </div>

    )
};

export default System;