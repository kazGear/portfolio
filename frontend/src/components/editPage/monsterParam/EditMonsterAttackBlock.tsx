import { EditMonsterDTO } from "../../../types/Edit";
import CommonBorderTd from "../../common/CommonBorderTd";
import CommonInput from "../../common/CommonInput";

interface ArgProps {
    monster: EditMonsterDTO;
}

const EditMonsterAttackBlock = ({monster}: ArgProps) => {
    return (
        <CommonBorderTd>
            <CommonInput styleObj={{width: "50px", textAlign: "right"}}
                    inputType="number"
                    defaultValue={monster.attack}
                    labelTitle=""
                    onChange={(e: React.ChangeEvent<HTMLInputElement> | undefined) => {
                        monster.afterAttack = parseInt(e!.target.value);
                        monster.isChanged = true;
                    }}/>
        </CommonBorderTd>
    );
}

export default EditMonsterAttackBlock;