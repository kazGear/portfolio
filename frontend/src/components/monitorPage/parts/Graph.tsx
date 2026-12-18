import type { ReactNode } from "react";
import styled from "styled-components";
import { COLORS } from "../../../lib/Constants";

export const GraphTitle = styled.h2`
    min-width: 0;
    max-width: 100%;
    margin: 0;
    font-size: 1rem;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
`;

export const GraphFrame = styled.section`
    min-width: 0;
    border: 1px solid ${COLORS.BORDER};
    padding: 12px;

    p {
        margin: 8px 0 0;
        font-size: 0.85rem;
    }
`;

export const GraphHeader = styled.div`
    display: flex;
    flex-wrap: wrap;
    justify-content: space-between;
    gap: 8px;
`;

export const GraphArea = styled.div`
    height: 180px;
`;

interface GraphProps {
    metricName: string;
    unit: string;
    children: ReactNode;
}

export const Graph = ({ metricName, unit, children }: GraphProps) => (
    <GraphFrame>
        <GraphHeader>
            <GraphTitle>{metricName}（{unit}）</GraphTitle>
        </GraphHeader>
        <GraphArea>{children}</GraphArea>
    </GraphFrame>
);
