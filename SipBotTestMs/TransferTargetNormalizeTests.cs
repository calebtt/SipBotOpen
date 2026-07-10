using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SipBot.Tests;

[TestClass]
public class TransferTargetNormalizeTests
{
    [DataRow("sip:<extension>@pbx.example.com", "pbx.example.com", "sip:<extension>@pbx.example.com")]
    [DataRow("<extension>@pbx.example.com", "pbx.example.com", "sip:<extension>@pbx.example.com")]
    [DataRow("<extension>", "pbx.example.com", "sip:<extension>@pbx.example.com")]
    [DataRow(" <extension> ", "pbx.example.com", "sip:<extension>@pbx.example.com")]
    [DataRow("<extension>", "sip:pbx.example.com", "sip:<extension>@pbx.example.com")]
    [DataTestMethod]
    public void NormalizeTransferTarget_AcceptsCommonForms(string input, string server, string expected)
    {
        Assert.AreEqual(expected, StreamingVoiceSipBotClient.NormalizeTransferTarget(input, server));
    }
}
