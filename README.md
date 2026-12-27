# +2 Bot
A bot that interprets twitch chat messages via streamer.bot and tallies them in a folder on your desktop. Can also be used to display the total amount gained at the end of a stream.

### Feature List
- Counting floating point vs only integer values from chats.
- Limiting chats of values above +2 or below -2 to those values. (>2 will round down to 2.)
- Frequency of taking in chat message information.
- Cancelling out amounts within the same chat message to spit out a relevant value between 2 and -2.

## Quick Start
1. Move this folder to your desktop
2. Download Streamerbot
3. In Streamerbot, set up connections to OBS and Twitch
4. Paste the Action Code

The bot by default will writes its data to a variable called 'path.'
## Relocating +2 Bot's Data Folder
If you'd like to write change the directory where +2 Bot will store its tallies:
1. Open the C# subaction
2. Find the variable called `path`
3. Change the directory path to the new location of the folder

> [!IMPORTANT]
> Make sure to click save and compile!
