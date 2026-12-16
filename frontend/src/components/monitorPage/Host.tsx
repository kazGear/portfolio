import styled from "styled-components";
import { Metric } from "../../types/Monitor";
import { useEffect, useState } from "react";
import Cpu from "./graph/Cpu";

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
                <Cpu recentMetrics={recentMetrics}/>
                <p>グラフ2</p>
                <p>グラフ3</p>
            </GraphDiv>
        </div>

    )
};

export default System;