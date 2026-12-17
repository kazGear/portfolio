import styled from "styled-components";

const Div = styled.div`
    height: 170px;
    padding-top: 20px;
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