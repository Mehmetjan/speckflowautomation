/*
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RestSharp;
using RestSharp.Authenticators;
using RestSharp.Serialization.Json;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace Treasury_4TestAutomation.APItest
{
    [TestFixture]
    internal class TestCustomerAPI
    {
        [Test]
        public void getALl()
        {
            var client = new RestClient("baseURI");
            client.Authenticator = new HttpBasicAuthenticator("username", "password");

            var request = new RestRequest("getId/getAll", Method.GET);

            var response = client.Get(request);
            
            var deserialize = new JsonDeserializer();
            var output = deserialize.Deserialize<Dictionary<string, string>>(response);
            var result = output["id"];
            Assert.That(result, Is.EqualTo("expected id"),"Test failed");

        }
    }
}


*/