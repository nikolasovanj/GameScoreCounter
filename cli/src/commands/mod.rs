use anyhow::Result;
use crate::api::Api;

pub mod auth;
pub mod users;

pub trait Run {
    fn run(self, api: &Api) -> Result<()>;
}