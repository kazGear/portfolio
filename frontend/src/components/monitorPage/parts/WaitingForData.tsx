import styled from "styled-components";
import { MESSAGES } from "../../../lib/Constants";

const Message = styled.p`
    padding-left: 20px;
`;

const WaitingForData = () => <Message>{MESSAGES.WAITING_FOR_DATA}</Message>;

export default WaitingForData;
