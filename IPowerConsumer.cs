namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    public interface IPowerConsumer
    {
        double GetCurrentPowerDraw();
        void CutPower();
    }
}
