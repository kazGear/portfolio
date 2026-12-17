import styled from "styled-components";
import { useEffect, useState } from "react";
import { COLORS, KEYS, SIZE, USER_ROLE } from "../lib/Constants";
import { useCheckLogin } from "../hooks/useHooksOfIndex";
import ToLoginPageBlock from "../components/indexPage/ToLoginPageBlock";
import ToUserPageBlock from "../components/indexPage/ToUserPageBlock";
import ToBattlePageBlock from "../components/indexPage/ToBattlePageBlock";
import ToBattleResultPageBlock from "../components/indexPage/ToBattleResultPageBlock";
import ToShopPageBlock from "../components/indexPage/ToShopPageBlock";
import ToEditPageBlock from "../components/indexPage/ToEditPageBlock";
import ToGuitarGalleryBlock from "../components/indexPage/ToGuitarGalleryBlock";
import ToCareerPageBlock from "../components/indexPage/ToCareerPageBlock";
import ToJobBlock from "../components/indexPage/ToJobBlock";
import ToJobAnalyzeBlock from "../components/indexPage/ToJobAnalyzeBlock";
import ToMonitorBlock from "../components/indexPage/ToMonitorBlock";

const LinkFrame = styled.div`
    width: 90%;
    margin: 0px auto 0px;
`;
const MobileFrame = styled.div`
    width: 100%;
    margin: 0 20px 0 20px;
`;
const DesktopFrame = styled.div`
    width: 100%;
    margin: 0 20px 0 20px;

    @media (max-width: ${SIZE.MOBILE_LAYOUT_BREAKPOINT}) {
        display: none;
    }
`;
const Div = styled.div`
    display: flex;
    justify-content: space-around;
`;

const fontColor: string    = COLORS.MAIN_FONT;
const backColor: string    = COLORS.MENU_DISABLED;
const classOfAnime: string = "noneAnimation";

const titleStyle: {} = {
    color: fontColor,
    background: backColor,
    cursor: "default",
}

const IndexPage = () => {
    const [usableSettings, setUsableSettings] = useState(false);
    const validToken = useCheckLogin();
    const authorizedPerson: number[] =
        [USER_ROLE.ADMIN, USER_ROLE.SUPER_ADMIN];

    /**
     * 設定メニューを使用できるか
     */
    useEffect(() => {
        const role = localStorage.getItem(KEYS.USER_ROLE);
        setUsableSettings(authorizedPerson.includes(Number.parseInt(role!)));
    }, []);

    return (
        <LinkFrame>
            <Div>
                <MobileFrame>
                    {/* ギターギャラリー */}
                    <ToGuitarGalleryBlock />
                </MobileFrame>

                <DesktopFrame>
                    {/* 戦闘ページ */}
                    <ToBattlePageBlock validToken={validToken}
                                       classOfAnime={classOfAnime}
                                       titleStyle={titleStyle}/>
                </DesktopFrame>
            </Div>

            <Div>
                <DesktopFrame>
                    {/* 案件検索 */}
                    <ToJobBlock />
                </DesktopFrame>

                <DesktopFrame>
                    {/* 案件分析 */}
                    <ToJobAnalyzeBlock />
                </DesktopFrame>
            </Div>

            <Div>
                <DesktopFrame>
                    {/* 経歴書ページ */}
                    <ToCareerPageBlock/>
                </DesktopFrame>

                <DesktopFrame>
                    {/* ログインページ */}
                    <ToLoginPageBlock />
                </DesktopFrame>
            </Div>

            <Div>
                <DesktopFrame>
                    {/* 戦闘レポートページ */}
                    <ToBattleResultPageBlock validToken={validToken}
                                             classOfAnime={classOfAnime}
                                             titleStyle={titleStyle}/>
                </DesktopFrame>

                <DesktopFrame>
                    {/* ショップページ */}
                    <ToShopPageBlock validToken={validToken}
                                     classOfAnime={classOfAnime}
                                     titleStyle={titleStyle}/>
                </DesktopFrame>
            </Div>

            <Div>
                <DesktopFrame>
                    {/* ユーザーページ */}
                    <ToUserPageBlock validToken={validToken}
                                     classOfAnime={classOfAnime}
                                     titleStyle={titleStyle} />
                </DesktopFrame>

                <DesktopFrame>
                    {/* 設定ページ */}
                    <ToEditPageBlock isValid={validToken && usableSettings}
                                     classOfAnime={classOfAnime}
                                     titleStyle={titleStyle}/>
                </DesktopFrame>
            </Div>

            <Div>
                <MobileFrame>
                    {/* 監視モニタページ */}
                    {/* <ToMonitorBlock/> */}
                </MobileFrame>
            </Div>
        </LinkFrame>
    );
};

export default IndexPage;
