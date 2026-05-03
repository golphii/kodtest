# KYC Aggregation Service

### 1\. **Infrastructure**

* I would split the repo in two, separating the reading/writing, if it gets much bigger.
* There should probably be some formatting of the ssn insire CustomerDataClient prior to calls.

### 2\. **Contracts**

* Targeting netstandard2.1 since I don´t know the clients and perhaps they want a nuget.

### 3\. **Application**

* I tend to put interfaces on mappers to minimize the setup during testing.. but not this time.
* Should the Application layer grow the queries/handlers should live in separate folders.
* Unsure how to treat those lists of addresses, emails and phonenumbers. I see now that I should have at least used the first non-preferred item for email/phone.
* DomainException totally unused atm I see now.

### 4\. **Api**

* Struggled a bit with getting the openapi documentation correct, haven´t done that much before.
* It got a bit messy in RegisterEndpointsExtensions for just one endpoint so something needs to be done there.
* ...and the weatherforecast http call is still there i see, sorry :)

Cheers!