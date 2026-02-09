Feature: People endpoints
  As an API consumer
  I want to manage people
  So that I can query and maintain records

  Scenario: Scroll returns results and a token
    When I request the first scroll page with page size 5
    Then the response status code should be 200
    And the response should include a scroll token header
    And the response should include people results

  Scenario: Scroll with token returns the next page
    When I request the first scroll page with page size 5
    And I request the next scroll page using the token
    Then the response status code should be 200
    And the response should include people results
    And the next page should start after the previous page

  Scenario: Scroll with invalid token returns server error
    When I request the scroll page with an invalid token
    Then the response status code should be 400
    And the response should include validation errors for "Token"

  Scenario: Scroll with page size zero returns bad request
    When I request the first scroll page with page size 0
    Then the response status code should be 400
    And the response should include validation errors for "PageSize"

  Scenario: Scroll with negative page size returns bad request
    When I request the first scroll page with page size -1
    Then the response status code should be 400
    And the response should include validation errors for "PageSize"

  Scenario: Scroll end of dataset returns no content
    When I request the full scroll page with page size 1000
    And I request the next scroll page using the token
    Then the response status code should be 204


  Scenario: Paging returns results and link headers
    When I request page 1 with page size 5
    Then the response status code should be 200
    And the response should include paging link headers
    And the response should include people results
    And the paging links should include page size 5

  Scenario: Paging without query parameters returns results
    When I request page 1 without query parameters
    Then the response status code should be 200

  Scenario: Paging with invalid page size returns bad request
    When I request page 1 with invalid page size
    Then the response status code should be 400

  Scenario: Paging with page number zero returns bad request
    When I request page 0 with page size 5
    Then the response status code should be 400
    And the response should include validation errors for "PageNumber"

  Scenario: Paging with negative page number returns bad request
    When I request page -1 with page size 5
    Then the response status code should be 400
    And the response should include validation errors for "PageNumber"

  Scenario: Paging with page number 2 includes prev and next links
    When I request page 2 with page size 5
    Then the response status code should be 200
    And the paging links should include a previous link
    And the paging links should include a next link

  Scenario: Paging far past the end returns no content
    When I request page 999 with page size 5
    Then the response status code should be 204


  Scenario: Paging with page size zero returns server error
    When I request page 1 with page size 0
    Then the response status code should be 400
    And the response should include validation errors for "PageSize"

  Scenario: Paging with negative page size returns bad request
    When I request page 1 with page size -5
    Then the response status code should be 400
    And the response should include validation errors for "PageSize"

  Scenario: Get by id returns a person
    Given an existing person is available
    When I request the person by id
    Then the response status code should be 200

  Scenario: Get by id returns not found for missing person
    When I request a missing person by id
    Then the response status code should be 404

  Scenario: Get by id returns not found for invalid id
    When I request a person with an invalid id
    Then the response status code should be 404

  Scenario: Get by government id returns a person
    Given an existing person is available
    When I request the person by government id
    Then the response status code should be 200

  Scenario: Get by government id returns not found for missing person
    When I request a missing person by government id
    Then the response status code should be 404

  Scenario: Create returns created
    When I create a person named "Ada" "Lovelace" with a unique government id
    Then the response status code should be 201
    And the response should include a location header

  Scenario: Create with missing fields returns bad request
    When I create a person with missing fields
    Then the response status code should be 400

  Scenario: Create with duplicate government id returns bad request
    Given an existing person is available
    When I create a person with a duplicate government id
    Then the response status code should be 400

  @create-domain-validation
  Scenario: Create returns domain validation errors
    When I create a person named "Domain" "Validation" with a unique government id
    Then the response status code should be 400


  @create-exception
  Scenario: Create returns server error on exception
    When I create a person named "Domain" "Exception" with a unique government id
    Then the response status code should be 500

  Scenario: Update returns no content
    Given a person exists for update
    When I update the person with new details
    Then the response status code should be 204

  Scenario: Update missing person returns no content
    When I update a missing person
    Then the response status code should be 204

  Scenario: Update with invalid id returns not found
    When I update the person with an invalid id
    Then the response status code should be 404

  Scenario: Update with missing fields returns bad request
    Given a person exists for update
    When I update the person with missing fields
    Then the response status code should be 400

  Scenario: Update with duplicate government id returns bad request
    Given two people exist
    When I update the second person using the first person's government id
    Then the response status code should be 400

  @update-domain-validation
  Scenario: Update returns domain validation errors
    Given a person exists for update
    When I update the person with new details
    Then the response status code should be 400

  @update-exception
  Scenario: Update returns server error on exception
    Given a person exists for update
    When I update the person with new details
    Then the response status code should be 500

  Scenario: Delete removes a person
    Given a person exists for deletion
    When I delete the person
    Then the response status code should be 204
    And the deleted person cannot be retrieved

  Scenario: Delete missing person returns no content
    When I delete a missing person
    Then the response status code should be 204

  Scenario: Delete with invalid id returns not found
    When I delete a person with an invalid id
    Then the response status code should be 404

