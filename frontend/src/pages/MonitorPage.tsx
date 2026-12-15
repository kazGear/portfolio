import { useState } from "react";
import styled from "styled-components";
import { COLORS } from "../lib/Constants";
import Top from "../components/monitorPage/Top";
import System from "../components/monitorPage/System";
import Process from "../components/monitorPage/Process";
import Database from "../components/monitorPage/Database";

type MonitorPageName = "Top" | "System" | "Process" | "Database";

const monitorPages: MonitorPageName[] = ["Top", "System", "Process", "Database"];

const Button = styled.button<{ $isSelected: boolean }>`
    background-color: ${({ $isSelected }) =>
        $isSelected ? COLORS.ACCENT_FONT_GREEN : COLORS.DARK_BACKGROUND
    };
    color: ${({ $isSelected }) =>
        $isSelected ? COLORS.DARK_BACKGROUND : COLORS.BRIGHT_FONT
    };
    border: 1px solid ${COLORS.ACCENT_FONT_GREEN};
    cursor: pointer;
    padding: 8px 16px;
    white-space: nowrap;
`;

const MonitorPage = () => {
    const [selectedPage, setSelectedPage] = useState<MonitorPageName>("Top");

    return (
        <div style={{ background: COLORS.DARK_BACKGROUND, color: COLORS.BRIGHT_FONT, minHeight: "100vh" }}>
            <div style={{ display: "flex", flexWrap: "nowrap", gap: "8px", overflowX: "auto" }}>
                {monitorPages.map(page =>
                    <Button
                        key={page}
                        type="button"
                        onClick={() => setSelectedPage(page)}
                        aria-pressed={selectedPage === page}
                        $isSelected={selectedPage === page}
                    >
                        {page}
                    </Button>
                )}
            </div>

            <div>
                {selectedPage === "Top" && <Top />}
                {selectedPage === "System" && <System />}
                {selectedPage === "Process" && <Process />}
                {selectedPage === "Database" && <Database />}
            </div>
        </div>
    );
};

export default MonitorPage;