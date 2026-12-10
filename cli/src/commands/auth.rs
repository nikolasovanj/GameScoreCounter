use anyhow::{Context, Result};
use serde_json::json;

use crate::{api::Api, token};

pub fn login(api: &Api, username: &str) -> Result<()> {
    let password = rpassword::prompt_password("Enter Password: ")?;
    let res = api.post(
        "/auth/login", 
        json!({"username": username, "password": password}),
    )?;
    let jwt = res["data"]["token"].as_str().context("no access token in response")?;
    token::save(jwt)?;
    println!("Logged in.");

    Ok(())
}

pub fn logout() -> Result<()> {
    token::clear()
}
