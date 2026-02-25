namespace UrbanStep.Application.Usecase.Order_UC.StatePattern.Context
{
    public enum OrderAction
    {
        Confirm,      // Admin/Staff: ChoXacNhan -> DangDongGoi
        Cancel,       // Admin/Staff/Customer: ChoXacNhan -> DaHuy (hoặc guard khác)
        ToDelivering, // Admin/Staff: DangDongGoi -> DangGiao
        Complete      // Shipper: DangGiao -> DaGiaoThanhCong
    }
}
