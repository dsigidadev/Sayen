# Sayen Discord Bot

A modern Discord bot built with .NET and Discord.Net library, designed to enhance server management and user interaction. This project demonstrates clean architecture principles, modern C# practices, and robust Discord API integration.

## ✨ Key Features

* **Server Statistics Tracking**: Comprehensive monitoring of server activity and user engagement.
* **Experience System (ОВ)**: Tracks and awards "Очки Взлома" (Hack Points) - the server's internal experience points.
* **Economy System (HSCoin)**: Manages HSCoin, the server's internal currency.
* **Activity-Based Rewards**: Automatically rewards active users in both text and voice channels.
* **Discord Integration**: Seamless connection with Discord servers using Discord.Net library.
* **Command System**: Modular command architecture for easy extensibility.
* **Event Handling**: Real-time response to Discord events and user interactions.
* **Docker Support**: Containerized deployment for consistent environments.
* **Configuration Management**: Flexible configuration system for different environments.
* **Automated Deployment**: Simple startup scripts for quick deployment.

## 🎮 Server Economy & Progression

Sayen bot actively monitors server activity and rewards engaged members:

* **ОВ (Очки Взлома)**: Internal experience points earned through active participation
* **HSCoin**: Server's internal currency for the economy system
* **Activity Tracking**: Points and coins are awarded to players who actively communicate in:
  - Text channels (messages, discussions)
  - Voice channels (voice chat participation)

## 🛠️ Technology Stack

* **.NET**: Modern .NET platform with latest C# features.
* **Discord.Net**: Official .NET library for Discord API integration.
* **ASP.NET Core**: For building robust and scalable application architecture.
* **Docker**: Containerization for easy deployment and scaling.
* **Shell Scripts**: Automated startup and deployment procedures.

## 🚀 Getting Started

### Prerequisites

* **.NET SDK** (version 6.0 or higher recommended).
* **Docker** (optional, for containerized deployment).
* **Discord Bot Token** from [Discord Developer Portal](https://discord.com/developers/applications).

### Running the Application

#### Method 1: Local Development

1. Clone the repository:
```bash
git clone https://github.com/yourusername/Sayen.git
cd Sayen
```

2. Configure your bot token:
   - Create a configuration file or set environment variables
   - Add your Discord Bot Token
   - Configure other bot settings as needed

3. Build the solution:
```bash
dotnet build Sayen.sln
```

4. Run the bot:
```bash
dotnet run --project Sayen.DiscordUI
```

#### Method 2: Docker Deployment

1. Use the provided startup script:
```bash
chmod +x start.sh
./start.sh
```

2. Or build and run manually:
```bash
docker build -t sayen-bot .
docker run -d --name sayen sayen-bot
```

## 🔐 Configuration

Configure the bot by setting up environment variables or creating a configuration file with your Discord Bot Token and other necessary settings.

## 📋 Bot Commands

### Slash Commands

| Command | Description | Usage |
|---------|-------------|-------|
| `/shop` | Open the server shop 🛒 | `/shop` |
| `/leaderboard` | Display leaderboard of top users by Hack Points 🏆 | `/leaderboard` |
| `/level` | View your personal statistics and level 📊 | `/level` |
| `/roles` | Display roles available for each level 🤖 | `/roles` |
| `/balance` | View your crypto wallet information 🪙 | `/balance` |
| `/transfer` | Transfer HS Coins to another user 📨 | `/transfer @user amount` |

### Inventory Commands

| Command | Description | Usage |
|---------|-------------|-------|
| `/inventory show` | Display items in your inventory. Use `[USER]` parameter to view another user's inventory (if accessible) 🎒 | `/inventory show [@user]` |
| `/inventory lock` | Hide your inventory so other users cannot view it 🔒 | `/inventory lock` |

### Background Event Handlers

The bot includes several automated monitoring features:

**Activity Tracking:**
* **Text Channel Activity**: Monitors messages and awards ОВ and HSCoin for active participation
* **Voice Channel Activity**: Tracks time spent in voice channels and rewards accordingly

**Message Monitoring:**
* **Message Updates**: Tracks message edits and logs them to admin channels
* **Message Deletions**: Records deleted messages with content for moderation purposes

**Voice Channel Monitoring:**
* **Join Events**: Logs when users join voice channels
* **Move Events**: Tracks when users move between voice channels
* **Leave Events**: Records when users leave voice channels

All monitoring events are logged to designated admin channels for server moderation and oversight.

## 🏛️ Architectural Highlights

This project demonstrates several modern .NET and Discord bot development practices:

* **Modular Design**: Commands and features are organized into separate modules for maintainability.
* **Dependency Injection**: Services are injected via DI container, promoting testability and loose coupling.
* **Async/Await Pattern**: Fully asynchronous operations for optimal performance.
* **Docker Containerization**: Ensures consistent deployment across different environments.
* **Error Handling**: Comprehensive error handling and logging for production reliability.
* **Modern C# Features**: Utilizes latest C# language features for clean and efficient code.

## 📝 License

This project is licensed under the MIT License. See the **LICENSE** file for details.