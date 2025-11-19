# Lucifer-Lighting

# Project Info
* Client – Lucifer Lighting
* Website - www.luciferlighting.com
* Current CMS – Kentico 7

# Notes document 
[**https://docs.google.com/document/d/1tOCB_Y0fe829JgAdUFhu6CwFtue2sOyAvykFPfQNMAQ/edit#heading=h.h52zqjkq4fap**](https://docs.google.com/document/d/1tOCB_Y0fe829JgAdUFhu6CwFtue2sOyAvykFPfQNMAQ/edit#heading=h.h52zqjkq4fap)
    
# Environment Set Up

## GIT
* Repo is available at [**https://github.com/4hilton/lucifer-lighting.git**](https://github.com/4hilton/lucifer-lighting.git)
* When cloning, the website, make sure to use SSH (not HTTPS) prevent the need to specify a username/password combo for GIT operations.

## Database
To connect with database use following connection string
```
<connectionStrings>
    <clear />
    <add name="CMSConnectionString" connectionString="Data Source=devsc.c3m2k1hahmpc.eu-central-1.rds.amazonaws.com;Initial Catalog=Kentico12;Integrated Security=False;Persist Security Info=False;User ID=dipender;Password=***;Connect Timeout=60;Encrypt=False;Current Language=English;" />
  </connectionStrings>
  ```
* For database password see notes  

## Clone/Pull code and compile solution
* Perform a git clone (TIP: use ssh to not have to specify a user/pass combo for every opertaion) and pull the latest codebase from the following  Git repo: [**https://github.com/4hilton/lucifer-lighting.git**](https://github.com/4hilton/lucifer-lighting.git)
* Make sure to pull in **master** branch. Base all feature branches off of **master** branch and name branch using **feature/*featureBranchNameHere*** naming convention
* Once git clone completed, there will be two solution "lucifer-lighting/Kentico/CMS/" and "lucifer-lighting/Kentico/LuciferLighting/"
* Build both the solutions within VS 2019
* Add above mentioned connection string in web.config file for both the projects 


## IIS
* Configure two sites in IIS for CMS desk and MVC(frontend).
* Configure IIS to create a **local.luciferlighting.com** app pool and **local.luciferlighting.com** web site pointing to the website CMS/
* Make sure to give the app pool security permissions on the CMS/ folder to "modify" the contents
* Add bindings to the application to listen on ports **80** and **443** on **127.0.0.1** and set the hostname on both bindings to utilize **local.luciferlighting.com**
* "Poison" your **hosts** file so that **local.luciferlighting.com** points to **127.0.0.1**

## Persentation URL in Kentico CMS
* Login into CMS desk with Admin account
* Go to site application in CMS desk take MVC application URL and set it as persentation url.

## How to connect staging server 
* Download and inastall radmin from here - (https://www.radmin.com)
* See server details in notes document (https://docs.google.com/document/d/1tOCB_Y0fe829JgAdUFhu6CwFtue2sOyAvykFPfQNMAQ/edit#heading=h.h52zqjkq4fap)

## Deployment
* Use Staging application for Database changes.
* Publish the MVC application to deploy.
* Use Radmin file transfer tool to move publish code/files from local to staging.

## Old staging CMS Admin Credentials
* **URL:**  http://staging.luciferlighting.com/CMSPages/logon.aspx?ReturnUrl=%2fCMSdesk%2f
* **Username:** ServerSide
* **PW:**   Lighting1

## staging CMS Admin Credentials
* **URL:**  http://lucifer-lighting.serverside.net/CmsDesk/Admin
* **Username:** administrator
* **PW:**   8'tYVX&h5$5GxH]Q



See for design: https://drive.google.com/drive/u/1/folders/1fIGW6tvrGFmrq-LBxOle2RHbF1el-0rA

## Staging website:
 HTML Layout - http://lucifer-lighting.serverside.net/design/ 
 
 Kentico12 CMS - http://lucifer-lighting.serverside.net/CmsDesk/
 
 Kentico12 MVC - http://lucifer-lighting.serverside.net/LLMVC/
