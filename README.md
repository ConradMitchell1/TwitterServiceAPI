How to use:
To use this program make sure that you sign your account up with the developer twitter platform: https://developer.x.com/en 
While setting up make sure that you store all important keys that you need, then follow this tutorial to get the UserAccessToken and RefreshToken : https://docs.x.com/fundamentals/authentication/oauth-2-0/authorization-code
Make sure that you enable read and write access for your app, otherwise you won't be able to post messages to twitter.
Afterwards, ensure that you have the UserAccessToken, RefreshToken, ClientID, and ClientSecret, then store those in appsettings. After this you should be able to post to twitter, and refresh the token.
If you refresh your token make sure to update the UserAccessToken and RefreshToken in appsettings. UserAccessToken typically lasts for 2 hours.
