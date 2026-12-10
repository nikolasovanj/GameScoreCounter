use anyhow::Result;
use reqwest::{blocking::Client, Method};
use serde_json::Value;
use std::{env, time::Duration};

use crate::token;

pub struct Api {
    base: String,
    client: Client,
    token: Option<String>,
}

impl Api {
    pub fn new() -> Result<Self> {
        Ok(Self {
            base: env::var("MUAPI_URL").unwrap_or_else(|_| "http://localhost:5064/api".into()),
            client: Client::builder().timeout(Duration::from_secs(10)).build()?,
            token: token::load(),
        })
    }

    fn request(&self, method: Method, path: &str, body: Option<Value>) -> Result<Value> {
        let mut req = self.client.request(method, format!("{}{}", self.base, path));
        if let Some(token) = &self.token {
            req = req.bearer_auth(token);
        }
        if let Some(body) = body {
            req = req.json(&body);
        }

        let text = req.send()?.error_for_status()?.text()?;
        if text.is_empty() {
            return Ok(Value::Null);
        }
        Ok(serde_json::from_str(&text)?)
    }

    pub fn get(&self, path: &str) -> Result<Value> {
        self.request(Method::GET, path, None)
    }

    pub fn post(&self, path: &str, body: Value) -> Result<Value> {
        self.request(Method::POST, path, Some(body))
    }

    // pub fn delete(&self, path: &str) -> Result<Value> {
    //     self.request(Method::DELETE, path, None)
    // }
}

pub fn print_json(value: &Value) -> Result<()> {
    if !value.is_null() {
        println!("{}", serde_json::to_string_pretty(value)?);
    }
    Ok(())
}