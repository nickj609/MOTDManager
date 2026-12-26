# Security Policy
MOTDManager security policy guidelines.

## Supported Versions
Security fixes go into the next release. MOTDManager follows [Semantic Versioning](https://semver.org), so moving to the latest 1.x release keeps your settings working.

| Version | Supported |
| ------- | --------- |
| The latest release | Yes |
| Older releases | No: update to the latest release |

> [!IMPORTANT]
> Fixes aren't backported to older releases. If you run an older version, update to the latest release before reporting an issue.

## Reporting a Vulnerability
We encourage responsible disclosure of security vulnerabilities. If you believe you have found a vulnerability in the MOTDManager plugin, please [submit a vulnerability report!](https://github.com/nickj609/MOTDManager/security/advisories/new)
> [!NOTE]
> - We will acknowledge your report within 72 hours.
> - We do not offer rewards for vulnerability reports or fixes.
> - Once a fix is available, we will publicly announce the vulnerability and the corresponding patch version.

We appreciate your help in keeping MOTDManager secure!

## What MOTDManager stores
The plugin's `data/agreed.txt` has the SteamID64 of each player who agreed to a page or closed it, and which text it was. Nothing is sent anywhere, and the plugin makes no connections of its own. Your pages are public: every player can read them, so don't put passwords in them.

### Additional Information
> [!CAUTION]
> This plugin is intended for use on Counter-Strike 2 servers, which are inherently insecure environments. It is important to take additional security measures to protect your server, such as keeping the server software up to date and using strong passwords.

We recommend using a reputable hosting provider that offers security features such as firewalls and intrusion detection systems.
By following these guidelines, you can help to ensure the security of your Counter-Strike 2 server and your players.
