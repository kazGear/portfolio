import styled from "styled-components";
import { Metric } from "../../types/Monitor";

const GraphDiv = styled.div`
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    width: 95%;
    margin: auto;
`;

interface ArgProps {
    recentMetrics: Metric[][] | null;
}

const System = ({recentMetrics}: ArgProps) => {
    return (
        <GraphDiv>
        {

            // metrics?.map(metric => (
            //     <div
            //         key={metric.metricName + "_" + metric.instanceId + "_" + metric.collectedAt}
            //         style={{ backgroundColor: "yellowgreen", margin: "10px", height: "100px" }}
            //     >
            //         <span style={{ textAlign: "left", marginLeft: "15px", overflowWrap: "anywhere"}}>{metric.category} {metric.metricName}</span><br/>
            //         <p style={{ textAlign: "center" }}>グラフをここに表示</p>
            //         <p style={{ textAlign: "center" }}>{metric.value} {metric.unit}</p>
            //     </div>
            // ))
        }
        </GraphDiv>

    )
};

export default System;