import MenuTitle from "../common/CommonMenuTitle";
import styled from "styled-components";
import { Link } from "react-router-dom";
import { COLORS } from "../../lib/Constants";
import CommonFrame from "../common/CommonFrame";

const Slink = styled(Link)`
    text-decoration: none;
    color: ${COLORS.MAIN_FONT};
`;
const Description = styled.p`
    margin: 10px
`;

const classOfAnime: string = "noneAnimation";

const ToMonitorBlock = () => {
    return (
        <div>
            <Slink to={"/MonitorPage"}>
                <MenuTitle title={"監視モニタ"} className={classOfAnime} />
            </Slink>

            <CommonFrame>
                <Description>
                    アプリケーションや実行環境の状態を、指標の推移から確認できます。<br/><br/>
                    CPU・メモリ・ネットワークなどの情報をグラフで表示し、負荷や変化を眺められます。<br/><br/>
                    カテゴリごとに、収集した情報を確認できます。
                </Description>
            </CommonFrame>
        </div>
    );
};

export default ToMonitorBlock;