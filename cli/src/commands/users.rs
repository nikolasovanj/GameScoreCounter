use anyhow::Result;
use clap::Subcommand;
use serde_json::json;

use crate::{api::{Api, print_json}, commands::Run};

#[derive(Subcommand)]
pub enum Users {
    List,
    Get {id: String},
    Create { name: String}
}

impl Run for Users {
    fn run(self, api: &Api) -> Result<()> {
        match self {
            Users::List => list(api),
            Users::Create { name } => create(api, name),
            Users::Get { id } => get(api, id),
        }
    }
}

fn list(api: &Api) -> Result<()> {
    print_json(&api.get("/user")?)
}

fn get(api: &Api, id: String) -> Result<()> {
    print_json(&api.get(&format!("/user/{id}"))?)
}

fn create(api: &Api, name: String) -> Result<()> {
    print_json(&api.post("/user", json!({"name": name}))?)
}