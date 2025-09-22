#!/bin/bash

# Run all tests w/ more detailed output
dotnet test\
    --logger "console;verbosity=detailed"\
    --filter "AccountsReceivable.Web.IntegrationTests"