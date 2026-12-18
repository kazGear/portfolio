import styled from "styled-components";
import { COLORS } from "../../../lib/Constants";

export const SectionStack = styled.div`
    display: grid;
    gap: 12px;
    width: 95%;
    margin: 0 auto;
    padding: 16px 0;
`;

export const Summary = styled.dl`
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 8px;
    margin: 0;
`;

export const Stat = styled.div`
    border: 1px solid ${COLORS.BORDER};
    padding: 8px;
    overflow-wrap: anywhere;

    dt {
        font-size: 0.85rem;
    }

    dd {
        margin: 8px 0 0;
        font-size: 1.1rem;
        font-variant-numeric: tabular-nums;
    }
`;
