import styled from "styled-components";
import { useEffect, useState } from "react";
import { COLORS, KEYS, USER_ROLE } from "../lib/Constants";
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
const ContentsFrame = styled.div`
    width: 50%;
    margin: 0 20px 0 20px;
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
                <ContentsFrame>
                    {/* ギターギャラリー */}
                    <ToGuitarGalleryBlock />
                </ContentsFrame>

                <ContentsFrame>
                    {/* 戦闘ページ */}
                    <ToBattlePageBlock validToken={validToken}
                                       classOfAnime={classOfAnime}
                                       titleStyle={titleStyle}/>
                </ContentsFrame>
            </Div>

            <Div>
                <ContentsFrame>
                    {/* 案件検索 */}
                    <ToJobBlock />
                </ContentsFrame>

                <ContentsFrame>
                    {/* 案件分析 */}
                    <ToJobAnalyzeBlock />
                </ContentsFrame>
            </Div>

            <Div>
                <ContentsFrame>
                    {/* 経歴書ページ */}
                    <ToCareerPageBlock/>
                </ContentsFrame>

                <ContentsFrame>
                    {/* ログインページ */}
                    <ToLoginPageBlock />
                </ContentsFrame>
            </Div>

            <Div>
                <ContentsFrame>
                    {/* 戦闘レポートページ */}
                    <ToBattleResultPageBlock validToken={validToken}
                                             classOfAnime={classOfAnime}
                                             titleStyle={titleStyle}/>
                </ContentsFrame>

                <ContentsFrame>
                    {/* ショップページ */}
                    <ToShopPageBlock validToken={validToken}
                                     classOfAnime={classOfAnime}
                                     titleStyle={titleStyle}/>
                </ContentsFrame>
            </Div>

            <Div>
                <ContentsFrame>
                    {/* ユーザーページ */}
                    <ToUserPageBlock validToken={validToken}
                                     classOfAnime={classOfAnime}
                                     titleStyle={titleStyle} />
                </ContentsFrame>

                <ContentsFrame>
                    {/* 設定ページ */}
                    <ToEditPageBlock isValid={validToken && usableSettings}
                                     classOfAnime={classOfAnime}
                                     titleStyle={titleStyle}/>
                </ContentsFrame>
            </Div>

            {/* <Div>
                <ContentsFrame>
                    // 監視モニタページ
                    <ToMonitorBlock/>
                </ContentsFrame>
            </Div> */}

            <h3 style={{
                color: `${COLORS.ACCENT_FONT_PINK}`,
                background: "white",
                height: "30px",
                borderRadius: "15px",
                }}>
                &emsp;※対応環境：PC(Chrome, edge推奨) ~ iPad mini(横画面1024px: safari推奨)
            </h3>
        </LinkFrame>
    );
};

export default IndexPage;
