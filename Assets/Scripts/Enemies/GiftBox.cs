public class GiftBox : Pickup
{
    protected override void Collect()
    {
        GameEvents.Sfx?.Invoke(SfxType.GiftPickup);
        GameManager.Instance.AddPower(1);
    }
}
