import { EditMonsterDTO } from "../../../types/Edit";
import CommonBorderTd from "../../common/CommonBorderTd";
import CommonInput from "../../common/CommonInput";

interface ArgProps {
    monster: EditMonsterDTO;
}

const EditMonsterSpeedBlock = ({monster}: ArgProps) => {
    return (
        <CommonBorderTd>
            <CommonInput styleObj={{width: "50px", textAlign: "right"}}
                    inputType="number"
                    defaultValue={monster.speed}
                    labelTitle=""
                    onChange={(e: React.ChangeEvent<HTMLInputElement> | undefined) => {
                        monster.afterSpeed = parseInt(e!.target.value);
                        monster.isChanged = true;
                    }}/>
        </CommonBorderTd>
    );
}

export default EditMonsterSpeedBlock;