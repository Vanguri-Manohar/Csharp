using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Webapi_1.Models;
namespace Webapi_1.Controllers
{
    [RoutePrefix("api/User")]
    public class PersonController : ApiController
    {
       static List<Person> personList = new List<Person>()
        {
            new Person{Id=1,PersonName="Yudishster",PersonJob="King",Gender="Male"},
            new Person{Id=2,PersonName="Draupadi",PersonJob="Queen",Gender="Female"},
            new Person{Id=3,PersonName="Bheem",PersonJob="Defence",Gender="Male"},
            new Person{Id=4,PersonName="Arjun",PersonJob="Archery",Gender="Male"},
            new Person{Id=5,PersonName="Nakul",PersonJob="Operations",Gender="Male"},

        };
        [HttpGet]
        [Route("All")]
        public IEnumerable<Person> Get()
        {
            return personList;
        }
        [HttpGet]
        [Route("Bymsg")]
        public HttpResponseMessage GetAllPersons()
        {
            //create a response object with both the data and status code

            HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.OK,personList);

            // incase we donot want to send any data but only response

            // HttpResponseMessage response1 = response1.Content = new StringContent("Received the req");

            return response;
        }

        [HttpGet]
        [Route("ById")]

        public IHttpActionResult GetPersonNameById(int Pid)
        {
            string pname = personList.Where(p => p.Id == Pid).SingleOrDefault()?.PersonName;
            if (pname == null)
            {
                return NotFound();
            }

            return Ok(pname);
        }

        //post1

        [HttpPost]
        [Route("AllPost")]

        public List<Person> PostAll([FromBody] Person person)
        {
            personList.Add(person);
            return personList;
        }

        //post 2

        [HttpPost]
        [Route("PersonPost")]

        public IEnumerable<Person> PersonPost([FromUri] int id,string name,string job)
        {
            Person person = new Person();
            person.Id = id;
            person.PersonName = name;
            person.PersonJob = job;
            personList.Add(person);
            return personList;
        }

        [HttpPut]
        [Route("updateperson")]

        public Person Put(int pid,[FromUri] string name,string job,string gender)
        {
            var pList = personList[pid - 1];
            pList.Id = pid;
            pList.PersonName = name;
            pList.PersonJob = job;
            pList.Gender = gender;

            return pList;
        }

        [HttpPut]
        [Route("Newput")]

        public Person Put(int pid,[FromBody]Person p)
        {
            personList[pid - 1] = p;
            return p;
        }

        [HttpDelete]
        [Route("Deleteperson")]

        public IEnumerable<Person>Delete(int id)
        {
            personList.RemoveAt(id - 1);
            return personList;
        }

    }
}
        