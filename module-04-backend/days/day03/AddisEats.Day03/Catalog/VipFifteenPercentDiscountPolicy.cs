namespace AddisEats.Catalog;

public class VipFifteenPercentDiscountPolicy : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.85m;
}
