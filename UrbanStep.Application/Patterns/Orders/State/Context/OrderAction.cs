namespace UrbanStep.Application.Patterns.Orders.State.Context
{
    public enum OrderAction
    {
        Confirm,      // Admin/Staff: ChoXacNhan -> DangDongGoi
        Cancel,       // Admin/Staff/Customer: ChoXacNhan -> DaHuy (hoáº·c guard khÃ¡c)
        ToDelivering, // Admin/Staff: DangDongGoi -> DangGiao
        Complete      // Shipper: DangGiao -> DaGiaoThanhCong
    }
}


