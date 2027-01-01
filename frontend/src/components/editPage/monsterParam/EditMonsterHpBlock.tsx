import { EditMonsterDTO } from "../../../types/Edit";
import CommonBorderTd from "../../common/CommonBorderTd";
import CommonInput from "../../common/CommonInput";

interface ArgProps {
    monster: EditMonsterDTO;
}

const EditMonsterHpBlock = ({monster}: ArgProps) => {
    return (
        <CommonBorderTd>
            <CommonInput styleObj={{width: "50px", textAlign: "right"}}
                    inputType="number"
                    defaultValue={monster.hp}
                    labelTitle=""
                    onChange={(e: React.ChangeEvent<HTMLInputElement> | undefined) => {
                        monster.afterHp = parseInt(e!.target.value);
                        monster.isChanged = true;
                    }}/>
        </CommonBorderTd>
    );
}

export default EditMonsterHpBlock;