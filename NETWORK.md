# Network boundaries

The app does not restrict destinations. It applies no host allowlists, no default proxy, no redirect blocking
and no .NET name-lookup check: a request goes where the caller says.

On its own the app talks to Steam (sign-in, ownership, the game download, Steam Cloud and the Workshop), to
Steam Cloud's storage at the signed addresses Steam returns for the player's own files, and to Mega Crit's and
Steam's sites for the game's own requests. An imported code mod runs in the app process and may open its own
connections, such as a relay or a lobby server it names; the player is told that a code mod runs with the app's
access before importing it.

Steam credentials stay in device-local protected storage: the stored refresh token is kept encrypted under a
Keychain key that Face ID, Touch ID or the passcode opens. Logs and saves stay on the device unless the player
shares them or presses Send.