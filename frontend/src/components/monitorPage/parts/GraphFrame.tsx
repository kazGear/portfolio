import styled from "styled-components";
import { COLORS } from "../../../lib/Constants";

const Div = styled.div`
    height: 180px;
    border: 1px solid ${COLORS.BORDER};
    margin: 5px;
`;

interface ArgProps {
    children: JSX.Element[];
}

const GraphFrame = ({children}: ArgProps) => {
    return (
        <Div>
            {children}
        </Div>
    )
}

export default GraphFrame;