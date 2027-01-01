export interface ShopDTO {
    shopId: string;
    shopName: string;
    winMoneyUntilCanUse: number;
};

export interface ItemDTO {
    itemId: string;
    itemName: string;
    itemPrice: number;
    remarks: string;
    itemImage: string;
    isPurchased: boolean;
};