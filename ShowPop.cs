/*
 * ============================================================================
 * 
 *    ##:::::::'##::::::::'##::::'##::::'##:::'########:'##:::'##:
 *    ##::::::: ##:::'##:: ###::'###::'####::: ##.....::. ##:'##::
 *    ##::::::: ##::: ##:: ####'####::.. ##::: ##::::::::. ####:::
 *    ##::::::: ##::: ##:: ## ### ##:::: ##::: ######:::::. ##::::
 *    ##::::::: #########: ##. #: ##:::: ##::: ##...::::::: ##::::
 *    ##:::::::...... ##:: ##:.:: ##:::: ##::: ##:::::::::: ##::::
 *    ########::::::: ##:: ##:::: ##::'######: ##:::::::::: ##::::
 *    ........::::::::..:::..:::::..:::......::..:::::::::::..::::
 * 
 * ============================================================================
 * 
 *                  [ Show Pop - by L4m1fy - v1.0.0 ]
 * 
 * ============================================================================
 * 
 * DISCLAIMER:
 * This plugin is provided "AS IS" without warranty of any kind, express or
 * implied. Use at your own risk. The author is not responsible for any
 * damage, data loss, or server issues that may occur from using this plugin.
 * Always backup your server before installing new plugins.
 * 
 * ============================================================================
 *
 * LICENSE AND DISTRIBUTION:
 * This plugin is the intellectual property of L4m1fy and is intended for
 * distribution solely by the original creator. All rights are reserved.
 * Unauthorized distribution, modification, or commercial use is strictly
 * prohibited without explicit written permission from the creator.
 *
 * ============================================================================
 * 
 * PERMISSIONS:
 *  - None
 *  
 * ============================================================================
 * 
 * COMMANDS:
 *  - !pop - Show server population info
 *  - /pop - Show server population info
 *  
 * ============================================================================
 * 
 * Author: L4m1fy | Version: 1.0.0
 * 
 * ============================================================================
 */

using ConVar;
using Oxide.Core;
using System;

namespace Oxide.Plugins
{
    [Info("Show Pop", "L4m1fy", "1.0.0")]
    [Description("Shows server population info")]
    class ShowPop : RustPlugin
    {
        void OnPlayerChat(BasePlayer player, string message, Chat.ChatChannel channel)
        {
            if (message.Contains("!pop"))
            {
                ShowPopInfo(player);
            }
        }

        [ChatCommand("pop")]
        void PopCommand(BasePlayer player, string command, string[] args)
        {
            ShowPopInfo(player);
        }

        void ShowPopInfo(BasePlayer player)
        {
            int online = BasePlayer.activePlayerList.Count;
            int connecting = ServerMgr.Instance.connectionQueue.joining.Count;
            int queue = ServerMgr.Instance.connectionQueue.queue.Count;
            int maxPlayers = ConVar.Server.maxplayers;

            string msg = $"<color=#6c5ce7>Server Population</color> \nOnline: {online}/{maxPlayers}";

            if (connecting > 0)
            {
                msg += $"\nConnecting: {connecting}";
            }

            if (queue > 0)
            {
                msg += $"\nQueue: {queue}";
            }

            SendReply(player, msg);
        }
    }
}