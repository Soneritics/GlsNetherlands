using GlsNetherlands.Models;
using Newtonsoft.Json;

namespace GlsNetherlands.Tests;

[TestFixture]
public class EnumSerializationTests
{
    [TestCase(ShipType.P, "\"p\"")]
    [TestCase(ShipType.F, "\"f\"")]
    [TestCase(AddresseeType.Business, "\"b\"")]
    [TestCase(AddresseeType.Private, "\"p\"")]
    [TestCase(TrackingLinkType.Unit, "\"u\"")]
    [TestCase(TrackingLinkType.Shipment, "\"s\"")]
    [TestCase(LabelResultType.Pdf, "\"pdf\"")]
    [TestCase(LabelResultType.ZplUtf8, "\"zplUtf8\"")]
    [TestCase(LabelResultType.None, "\"none\"")]
    [TestCase(ExpressServiceType.None, "\"none\"")]
    [TestCase(ExpressServiceType.T10, "\"t10\"")]
    [TestCase(LangCode.Nl, "\"nl\"")]
    [TestCase(LangCode.En, "\"en\"")]
    [TestCase(GlsPointType.ParcelShop, "\"parcelShop\"")]
    [TestCase(GlsPointType.ParcelLocker, "\"parcelLocker\"")]
    [TestCase(GlsPointsRequestType.All, "\"all\"")]
    [TestCase(GlsPointsRequestType.ParcelShops, "\"parcelShops\"")]
    [TestCase(GlsPointsRequestType.ParcelLockers, "\"parcelLockers\"")]
    public void Enum_SerializesUsingEnumMemberValue(object value, string expected)
    {
        var json = JsonConvert.SerializeObject(value);
        Assert.That(json, Is.EqualTo(expected));
    }

    [Test]
    public void GlsPointType_DeserializesCaseInsensitively()
    {
        var parcelShop = JsonConvert.DeserializeObject<GlsPointType>("\"ParcelShop\"");
        var parcelLocker = JsonConvert.DeserializeObject<GlsPointType>("\"ParcelLocker\"");

        Assert.Multiple(() =>
        {
            Assert.That(parcelShop, Is.EqualTo(GlsPointType.ParcelShop));
            Assert.That(parcelLocker, Is.EqualTo(GlsPointType.ParcelLocker));
        });
    }
}
