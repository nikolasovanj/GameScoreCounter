mod token;
mod api;
mod commands;

use anyhow::Result;
use clap::{Parser, Subcommand};
use commands::users::Users;
use commands::Run;

use crate::api::Api;

#[derive(Parser)]
#[command(name = "myapi", version)]
struct Cli {
    #[command(subcommand)]
    command: Command,
}
#[derive(Subcommand)]
enum Command {
    Login {username: String},
    Logout,
    #[command(subcommand)]
    Users(Users),
}

impl Run for Command {
    fn run(self, api: &Api) -> Result<()> {
        match self {
            Command::Login { username } => commands::auth::login(api, &username),
            Command::Logout => commands::auth::logout(),
            Command::Users(cmd) => cmd.run(api),
        }
    }
}

fn main() -> Result<()>{
    let cli = Cli::parse();
    let api = Api::new()?;

    cli.command.run(&api)
}
